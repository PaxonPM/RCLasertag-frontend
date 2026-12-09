import { formatNumber } from '../utils.js';

// mode 'public'   -> kort udgave til andre: kampe, sejrsprocent, sejre/nederlag
// mode 'detailed' -> fuld udgave til spillerens egen profil
export const PlayerStats = {
  props: {
    stats: { type: Object, required: true },
    mode: { type: String, default: 'public' },
  },
  computed: {
    detailed() {
      return this.mode === 'detailed';
    },
    hitsPerMatch() {
      if (!this.stats.matchesPlayed) return '—';
      return (this.stats.hitsLanded / this.stats.matchesPlayed)
        .toLocaleString('da-DK', { maximumFractionDigits: 1 });
    },
  },
  methods: { formatNumber },
  template: `
    <div class="stats">
      <div v-if="detailed" class="stat"><b data-testid="profile-score">{{ formatNumber(stats.score) }}</b>Score</div>
      <div class="stat"><b data-testid="stat-matches">{{ formatNumber(stats.matchesPlayed) }}</b>Kampe</div>
      <div class="stat"><b data-testid="stat-winrate">{{ Math.round(stats.winRate) }}%</b>Sejrsprocent</div>
      <div class="stat"><b data-testid="stat-winloss">{{ formatNumber(stats.wins) }} / {{ formatNumber(stats.losses) }}</b>Sejre / nederlag</div>
      <div v-if="detailed" class="stat"><b>{{ formatNumber(stats.hitsLanded) }}</b>Træffere</div>
      <div v-if="detailed" class="stat"><b>{{ hitsPerMatch }}</b>Træffere pr. kamp</div>
    </div>
  `,
};
