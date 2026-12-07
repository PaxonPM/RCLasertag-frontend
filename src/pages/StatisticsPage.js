import { PlayerStats } from '../components/PlayerStats.js';
import { loadPlayerStats } from '../playerStats.js';

export const StatisticsPage = {
  components: { PlayerStats },
  props: { username: { type: String, required: true } },
  data() {
    return { state: 'loading', snapshot: null, cached: false };
  },
  computed: {
    savedAt() {
      return new Date(this.snapshot.savedAt).toLocaleString('da-DK');
    },
  },
  async mounted() {
    if (!this.username) {
      this.state = 'missingUsername';
      return;
    }
    try {
      const { snapshot, cached } = await loadPlayerStats(this.username);
      this.snapshot = snapshot;
      this.cached = cached;
      this.state = 'found';
    } catch (error) {
      this.state = error.status === 404 ? 'notFound' : 'error';
    }
  },
  template: `
    <section class="narrow">
      <h1 class="display small">Spillerstatistik</h1>
      <p v-if="state === 'loading'" role="status">Indlæser statistik...</p>
      <template v-else-if="state === 'found'">
        <div class="form-card">
          <h2>{{ snapshot.username }}</h2>
          <p v-if="cached" class="muted" role="status">
            Viser statistik gemt {{ savedAt }}. API'en kunne ikke levere friske tal.
          </p>
          <p v-if="snapshot.matchesPlayed === 0" class="muted">Ingen kampe spillet endnu.</p>
          <PlayerStats :stats="snapshot" detailed />
        </div>
      </template>
      <p v-else-if="state === 'missingUsername'">
        Vælg en spiller fra <a href="/leaderboard">ranglisten</a> for at se statistik.
      </p>
      <p v-else-if="state === 'notFound'" class="error">Spilleren "{{ username }}" findes ikke.</p>
      <p v-else class="error">Kunne ikke hente spillerens statistik.</p>
      <p v-if="state === 'found' || state === 'error'">
        <a :href="'/' + encodeURIComponent(username)">Til spillerprofilen</a>
      </p>
    </section>
  `,
};
