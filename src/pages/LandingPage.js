import { api } from '../api.js';
import { TruckIllustration } from '../components/TruckIllustration.js';
import { formatNumber, initials } from '../utils.js';

export const LandingPage = {
  components: { TruckIllustration },

  data() {
    return {
      playerCount: null,
      totalHits: 0,
      recentPilots: [],
      joke: null,
    };
  },

  async mounted() {
    this.loadJoke();

    try {
      const players = await api.getPlayers();
      this.playerCount = players.length;
      this.totalHits = players.reduce((sum, p) => sum + p.hitsLanded, 0);
      this.recentPilots = players.slice(-4);
    } catch {}
  },

  methods: {
    formatNumber,
    initials,

    async loadJoke() {
      try {
        const { joke } = await api.getJoke();
        this.joke = joke;
      } catch {}
    },
  },

  template: `
    <section class="hero">
      <div class="hero-text">
        <h1 class="display" data-testid="hero-title">IND I<br><span class="orange">KAMPENS</span><br>ARENA</h1>
        <p class="lead">
          Rigtige fjernstyrede monstertrucks med laser på taget.
          Sensorer registrerer hver træffer. Kør mod andre spillere,
          og kæmp dig op ad ranglisten.
        </p>

        <div class="actions">
          <a href="/register" class="btn btn-primary" data-testid="create-account">OPRET SPILLER &rarr;</a>
        </div>

        <div class="pilots" v-if="playerCount !== null">
          <div class="avatars">
            <span v-for="p in recentPilots" :key="p.username">{{ initials(p.username) }}</span>
          </div>
          <p data-testid="pilot-count"><b>{{ formatNumber(playerCount) }} spillere</b> er med</p>
        </div>

        <div class="joke-card" v-if="joke" data-testid="joke">
          <small>DAGENS JOKE</small>
          <p>{{ joke }}</p>
        </div>
      </div>

      <div class="hero-art">
        <div class="float-card unit">
          <small>TRUCK</small>
          <b>INFERNO X</b>
          <span class="hp"><i style="width: 86%"></i></span>
          <span class="muted hp-text">86% HP</span>
        </div>

        <TruckIllustration />

        <div class="float-card hit" v-if="playerCount !== null">
          <small><i class="dot"></i> REGISTREREDE TRÆFFERE</small>
          <b>{{ formatNumber(totalHits) }}</b>
        </div>
      </div>
    </section>
  `,
};
