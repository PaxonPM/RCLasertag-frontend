import { api } from '../api.js';
import { getSession, isMe } from '../auth.js';
import { formatDate } from '../utils.js';
import { PlayerStats } from '../components/PlayerStats.js';

export const ProfilePage = {
  components: { PlayerStats },
  props: { username: { type: String, required: true } },

  data() {
    return {
      state: 'loading', // loading | found | notFound | error
      player: null,
      origin: window.location.origin,
      session: getSession(),
    };
  },

  computed: {
    // Den indloggede spiller ser sin egen profil -> vis også private oplysninger
    isOwnProfile() {
      return this.player !== null && isMe(this.player.username);
    },
  },

  async mounted() {
    try {
      this.player = await api.getPlayer(this.username);
      this.state = 'found';
    } catch (e) {
      this.state = e.status === 404 ? 'notFound' : 'error';
    }
  },

  methods: { formatDate },

  template: `
    <section class="narrow">
      <p v-if="state === 'loading'" class="muted">Indlæser...</p>

      <template v-if="state === 'found'">
        <p class="eyebrow">PILOT PROFILE <span v-if="isOwnProfile" class="badge" data-testid="profile-own-badge">DIN PROFIL</span></p>
        <h1 class="display small" data-testid="profile-username">{{ player.username }}</h1>
        <p class="muted">Profil-URL: <a :href="'/' + player.username">{{ origin }}/{{ player.username }}</a></p>

        <div class="form-card" v-if="isOwnProfile" data-testid="profile-account">
          <h3>Konto</h3>
          <p><b>Email:</b> <span data-testid="profile-email">{{ session.email }}</span></p>
          <p class="muted">Kun du kan se disse oplysninger.</p>
        </div>

        <div class="form-card">
          <h3>Truck</h3>
          <p data-testid="profile-truck">{{ player.truckName }}</p>
          <p><b>Medlem siden:</b> {{ formatDate(player.createdAt) }}</p>
        </div>

        <div class="form-card">
          <h3>Statistik</h3>
          <PlayerStats :stats="player" />
          <p><a :href="'/statistics.html?username=' + encodeURIComponent(player.username)">Se detaljeret statistik</a></p>
        </div>
      </template>

      <template v-if="state === 'notFound'">
        <h1 class="display small" data-testid="not-found">Spilleren "{{ username }}" findes ikke</h1>
        <a class="btn btn-primary" href="/register">Opret en spiller</a>
      </template>

      <template v-if="state === 'error'">
        <h2>Noget gik galt</h2>
        <p class="error" data-testid="profile-error">Kunne ikke hente spilleren fra API'en</p>
      </template>
    </section>
  `,
};
