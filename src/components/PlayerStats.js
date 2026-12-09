import { formatNumber } from '../utils.js';

export const PlayerStats = {
  props: {
    stats: { type: Object, required: true },
    detailed: Boolean,
  },
  computed: {
    hitsPerMatch() {
      if (!this.stats.matchesPlayed) return '—';
      return (this.stats.hitsLanded / this.stats.matchesPlayed)
        .toLocaleString('da-DK', { maximumFractionDigits: 1 });
    },
  },
  methods: { formatNumber },
  template: `
    <div class="stats">
      <div class="stat"><b data-testid="profile-score">{{ formatNumber(stats.score) }}</b>Score</div>
      <div class="stat"><b>{{ formatNumber(stats.matchesPlayed) }}</b>Kampe</div>
      <div class="stat"><b>{{ Math.round(stats.winRate) }}%</b>Sejrsprocent</div>
      <div class="stat"><b>{{ formatNumber(stats.wins) }} / {{ formatNumber(stats.losses) }}</b>Sejre / nederlag</div>
      <div class="stat"><b>{{ formatNumber(stats.hitsLanded) }}</b>Træffere</div>
      <div v-if="detailed" class="stat"><b>{{ hitsPerMatch }}</b>Træffere pr. kamp</div>
    </div>
  `,
};
