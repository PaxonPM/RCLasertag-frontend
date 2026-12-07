import { api } from '../api.js';
import { Avatar } from '../components/Avatar.js';

export const LeaderboardPage = {
  components: { Avatar },

  data() {
    return {
      state: 'loading',
      players: [],
    };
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
  },

  template: `
    <section class="narrow" aria-labelledby="leaderboard-title">
      <h1 id="leaderboard-title" class="display small">Leaderboard</h1>
      <p v-if="state === 'loading'" class="muted" role="status">Indlæser...</p>
      <p v-else-if="state === 'error'" class="error" role="alert" data-testid="leaderboard-error">
        Kunne ikke hente leaderboardet fra API'en
      </p>
      <div v-else class="form-card">
        <table class="leaderboard-table" aria-labelledby="leaderboard-title" data-testid="leaderboard-table">
          <thead>
            <tr>
              <th scope="col">#</th>
              <th scope="col">Player</th>
              <th scope="col">Wins / Losses</th>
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
    </section>
  `,
};
