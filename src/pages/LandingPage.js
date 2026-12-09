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
    // Hentes for sig, så en fejl her ikke skjuler spillertallene (og omvendt)
    this.loadJoke();

    try {
      const players = await api.getPlayers();
      this.playerCount = players.length;
      this.totalHits = players.reduce((sum, p) => sum + p.hitsLanded, 0);
      this.recentPilots = players.slice(-4); // de 4 nyeste piloter
    } catch {
      // Landing page virker også uden API - tallene bliver bare ikke vist
    }
  },

  methods: {
    formatNumber,
    initials,

    async loadJoke() {
      try {
        const { joke } = await api.getJoke();
        this.joke = joke;
      } catch {
        // Ingen joke - forsiden vises bare uden
      }
    },
  },

  template: `
    <section class="hero">
      <div class="hero-text">
        <h1 class="display" data-testid="hero-title">ENTER THE<br><span class="orange">BATTLE</span><br>ARENA</h1>
        <p class="lead">
          Real remote-controlled monster trucks. Roof-mounted lasers.
          Sensor-scored hits. Pilot your truck head-to-head against other
          players and climb the competitive ladder.
        </p>

        <div class="actions">
          <a href="/register" class="btn btn-primary" data-testid="create-account">CREATE ACCOUNT &rarr;</a>
        </div>

        <div class="pilots" v-if="playerCount !== null">
          <div class="avatars">
            <span v-for="p in recentPilots" :key="p.username">{{ initials(p.username) }}</span>
          </div>
          <p data-testid="pilot-count"><b>{{ formatNumber(playerCount) }} pilots</b> registered</p>
        </div>

        <div class="joke-card" v-if="joke" data-testid="joke">
          <small>JOKE OF THE DAY</small>
          <p>{{ joke }}</p>
        </div>
      </div>

      <div class="hero-art">
        <div class="float-card unit">
          <small>UNIT</small>
          <b>INFERNO X</b>
          <span class="hp"><i style="width: 86%"></i></span>
          <span class="muted hp-text">86% HP</span>
        </div>

        <TruckIllustration />

        <div class="float-card hit" v-if="playerCount !== null">
          <small><i class="dot"></i> HITS REGISTERED</small>
          <b>{{ formatNumber(totalHits) }}</b>
        </div>
      </div>
    </section>
  `,
};
