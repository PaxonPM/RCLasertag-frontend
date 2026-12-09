import { api } from '../api.js';

const POLL_MS = 500;

// Live-visning af en kamp. Henter kampen fra API'en hvert halve sekund,
// så HP følger med det der sker på Raspberry Pi'erne.
export const MatchPage = {
  props: { matchId: { type: Number, required: true } },

  data() {
    return {
      state: 'loading', // loading | found | notFound | error
      match: null,
      connectionLost: false,
      timer: null,
    };
  },

  computed: {
    isOver() {
      return this.match && (this.match.status === 'Finished' || this.match.status === 'Cancelled');
    },
    statusText() {
      switch (this.match?.status) {
        case 'Waiting': return 'Venter på at begge trykker READY på bilerne';
        case 'Countdown': return '3... 2... 1...';
        case 'Playing': return 'KAMP I GANG';
        case 'Finished': return this.match.winner ? `${this.match.winner} VANDT!` : 'KAMPEN ER SLUT';
        case 'Cancelled': return 'Kampen blev erstattet af en ny kamp';
        default: return '';
      }
    },
  },

  async mounted() {
    await this.load();
    if (this.state === 'found' && !this.isOver) {
      this.timer = setInterval(this.load, POLL_MS);
    }
  },

  unmounted() {
    clearInterval(this.timer);
  },

  methods: {
    async load() {
      try {
        this.match = await api.getMatch(this.matchId);
        this.state = 'found';
        this.connectionLost = false;
        if (this.isOver) clearInterval(this.timer);
      } catch (e) {
        if (this.state === 'found') {
          // Vi havde kampen, men mistede forbindelsen - prøv igen ved næste poll
          this.connectionLost = true;
        } else {
          this.state = e.status === 404 ? 'notFound' : 'error';
          clearInterval(this.timer);
        }
      }
    },

    hpPercent(hp) {
      return Math.round((hp / this.match.maxHp) * 100);
    },

    hpClass(hp) {
      const pct = hp / this.match.maxHp;
      return pct > 0.5 ? 'high' : pct > 0.2 ? 'mid' : 'low';
    },

    isWinner(player) {
      return this.match.status === 'Finished' && this.match.winner === player.username;
    },

    isLoser(player) {
      return this.match.status === 'Finished' && this.match.winner && this.match.winner !== player.username;
    },
  },

  template: `
    <section>
      <p v-if="state === 'loading'" class="muted">Indlæser kamp...</p>

      <template v-if="state === 'found'">
        <p class="eyebrow">MATCH #{{ match.id }}</p>
        <p class="match-status" :class="match.status.toLowerCase()" data-testid="match-status">{{ statusText }}</p>
        <p v-if="connectionLost" class="error" data-testid="match-connection">Mistede forbindelsen til API'en - prøver igen...</p>

        <div class="arena">
          <div v-for="(player, index) in [match.player1, match.player2]"
               :key="index"
               class="fighter"
               :class="[index === 0 ? 'left' : 'right', { winner: isWinner(player), loser: isLoser(player) }]"
               :data-testid="index === 0 ? 'player-left' : 'player-right'">
            <small class="muted">{{ index === 0 ? 'INVITERET AF · PI 1' : 'INVITERET · PI 2' }}</small>
            <a class="fighter-name" :href="'/' + player.username" data-testid="fighter-name">{{ player.username }}</a>
            <p class="muted fighter-truck">{{ player.truckName }}</p>

            <p class="fighter-hp" data-testid="fighter-hp">{{ player.hp }}<span> / {{ match.maxHp }} HP</span></p>
            <div class="hp-bar"><i :class="hpClass(player.hp)" :style="{ width: hpPercent(player.hp) + '%' }"></i></div>

            <p v-if="isWinner(player)" class="badge" data-testid="winner-badge">WINNER</p>
          </div>

          <div class="versus">VS</div>
        </div>

        <a v-if="isOver" class="btn btn-primary" href="/match" data-testid="new-match">NY KAMP &rarr;</a>
      </template>

      <template v-if="state === 'notFound'">
        <h1 class="display small" data-testid="match-not-found">Kamp #{{ matchId }} findes ikke</h1>
        <a class="btn btn-primary" href="/match">Opret en kamp</a>
      </template>

      <template v-if="state === 'error'">
        <h2>Noget gik galt</h2>
        <p class="error" data-testid="match-load-error">Kunne ikke hente kampen fra API'en</p>
      </template>
    </section>
  `,
};
