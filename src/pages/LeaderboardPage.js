import { api, toFormErrors } from '../api.js';
import { getSession, isAdmin, redirectToExpiredLogin } from '../auth.js';
import { Avatar } from '../components/Avatar.js';

export const LeaderboardPage = {
  components: { Avatar },

  data() {
    return {
      state: 'loading',
      players: [],

      // Administrator: nulstil ranglisten
      confirmingReset: false,
      resetting: false,
      resetError: '',
      resetDone: false,
    };
  },

  computed: {
    canReset() {
      return isAdmin();
    },
  },

  async mounted() {
    try {
      this.players = await api.getLeaderboard();
      this.state = 'loaded';
    } catch {
      this.state = 'error';
    }
  },

  methods: {
    profileUrl(username) {
      return '/' + encodeURIComponent(username);
    },

    // Administrator: sætter alles sejre, nederlag og træffere til 0 og henter ranglisten igen
    async resetLeaderboard() {
      this.resetError = '';
      this.resetDone = false;
      this.resetting = true;

      try {
        await api.resetLeaderboard(getSession().token);
        this.players = await api.getLeaderboard();
        this.resetDone = true;
      } catch (e) {
        if (e.status === 401) {
          redirectToExpiredLogin();
          return;
        }
        this.resetError = toFormErrors(e, []).error;
      } finally {
        this.confirmingReset = false;
        this.resetting = false;
      }
    },
  },

  template: `
    <section class="narrow" aria-labelledby="leaderboard-title">
      <h1 id="leaderboard-title" class="display small">Rangliste</h1>
      <p v-if="state === 'loading'" class="muted" role="status">Indlæser...</p>
      <p v-else-if="state === 'error'" class="error" role="alert" data-testid="leaderboard-error">
        Kunne ikke hente ranglisten fra API'en
      </p>
      <template v-else>
        <div class="form-card">
          <table class="leaderboard-table" aria-labelledby="leaderboard-title" data-testid="leaderboard-table">
            <thead>
              <tr>
                <th scope="col">#</th>
                <th scope="col">Spiller</th>
                <th scope="col">Sejre / nederlag</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(player, index) in players" :key="player.username" data-testid="leaderboard-row">
                <td>{{ index + 1 }}</td>
                <th scope="row">
                  <div class="player-cell">
                    <Avatar :id="player.avatar" size="sm" />
                    <a :href="profileUrl(player.username)">{{ player.username }}</a>
                  </div>
                </th>
                <td>{{ player.wins }} / {{ player.losses }}</td>
              </tr>
              <tr v-if="players.length === 0">
                <td colspan="3">Ingen spillere endnu</td>
              </tr>
            </tbody>
          </table>
        </div>

        <div class="form-card" v-if="canReset" data-testid="admin-panel">
          <h3>Administrator</h3>
          <button v-if="!confirmingReset" type="button" class="btn btn-danger btn-sm" @click="confirmingReset = true" data-testid="reset-leaderboard">
            NULSTIL RANGLISTEN
          </button>
          <template v-else>
            <p data-testid="reset-confirm-text">
              <b>Er du sikker?</b> Alle spilleres sejre, nederlag og point bliver sat til 0. Det kan ikke fortrydes.
            </p>
            <div class="actions compact">
              <button type="button" class="btn btn-danger btn-sm" :disabled="resetting" @click="resetLeaderboard" data-testid="confirm-reset-leaderboard">
                JA, NULSTIL ALT
              </button>
              <button type="button" class="btn btn-outline btn-sm" :disabled="resetting" @click="confirmingReset = false" data-testid="cancel-reset-leaderboard">
                FORTRYD
              </button>
            </div>
          </template>
          <p v-if="resetDone" class="muted" role="status" data-testid="reset-success">Ranglisten er nulstillet</p>
          <p v-if="resetError" class="error" role="alert" data-testid="reset-error">{{ resetError }}</p>
        </div>
      </template>
    </section>
  `,
};