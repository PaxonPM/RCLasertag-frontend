import { api, toFormErrors } from '../api.js';
import { formatNumber, formatDate } from '../utils.js';

export const ProfilePage = {
  props: { username: { type: String, required: true } },

  data() {
    return {
      state: 'loading', // loading | found | notFound | error
      player: null,
      origin: window.location.origin,

      showSettings: false,

      // Skift brugernavn
      usernameForm: { newUsername: '', currentPassword: '' },
      usernameErrors: {},
      usernameError: '',
      usernameSuccess: '',
      savingUsername: false,

      // Skift password
      passwordForm: { currentPassword: '', newPassword: '', confirmPassword: '' },
      passwordErrors: {},
      passwordError: '',
      passwordSuccess: '',
      savingPassword: false,
    };
  },

  async mounted() {
    try {
      this.player = await api.getPlayer(this.username);
      this.state = 'found';
    } catch (e) {
      this.state = e.status === 404 ? 'notFound' : 'error';
    }
  },

  methods: {
    formatNumber,
    formatDate,

    toggleSettings() {
      this.showSettings = !this.showSettings;
      this.usernameForm.newUsername = this.player.username;
    },

    async changeUsername() {
      this.usernameErrors = {};
      this.usernameError = '';
      this.usernameSuccess = '';
      this.savingUsername = true;

      try {
        // Brug player.username (ikke prop'en), så det også virker efter et tidligere navneskift
        this.player = await api.changeUsername(
          this.player.username,
          this.usernameForm.newUsername,
          this.usernameForm.currentPassword,
        );

        // Profilens URL er brugernavnet, så opdatér adresselinjen uden at genindlæse siden
        window.history.replaceState(null, '', '/' + encodeURIComponent(this.player.username));
        this.usernameForm.currentPassword = '';
        this.usernameSuccess = 'Brugernavnet er ændret';
      } catch (e) {
        const result = toFormErrors(e, ['newusername', 'currentpassword']);
        this.usernameErrors = result.errors;
        this.usernameError = result.error;
      } finally {
        this.savingUsername = false;
      }
    },

    async changePassword() {
      this.passwordErrors = {};
      this.passwordError = '';
      this.passwordSuccess = '';

      // Tjekkes kun i frontenden - API'en får kun det nye password én gang
      if (this.passwordForm.newPassword !== this.passwordForm.confirmPassword) {
        this.passwordErrors = { confirmpassword: 'De to passwords er ikke ens' };
        return;
      }

      this.savingPassword = true;
      try {
        await api.changePassword(
          this.player.username,
          this.passwordForm.currentPassword,
          this.passwordForm.newPassword,
        );
        this.passwordForm = { currentPassword: '', newPassword: '', confirmPassword: '' };
        this.passwordSuccess = 'Passwordet er ændret';
      } catch (e) {
        const result = toFormErrors(e, ['currentpassword', 'newpassword']);
        this.passwordErrors = result.errors;
        this.passwordError = result.error;
      } finally {
        this.savingPassword = false;
      }
    },
  },

  template: `
    <section class="narrow">
      <p v-if="state === 'loading'" class="muted">Indlæser...</p>

      <template v-if="state === 'found'">
        <p class="eyebrow">PILOT PROFILE</p>
        <h1 class="display small" data-testid="profile-username">{{ player.username }}</h1>
        <p class="muted">Profil-URL: <a :href="'/' + player.username">{{ origin }}/{{ player.username }}</a></p>
        <div class="actions compact">
          <a class="btn btn-primary btn-sm" :href="'/match?from=' + encodeURIComponent(player.username)" data-testid="profile-challenge">UDFORDR EN SPILLER &rarr;</a>
          <button type="button" class="btn btn-outline btn-sm" @click="toggleSettings" data-testid="profile-settings-toggle">
            {{ showSettings ? 'LUK INDSTILLINGER' : 'KONTOINDSTILLINGER' }}
          </button>
        </div>

        <div v-if="showSettings" data-testid="profile-settings">
          <form @submit.prevent="changeUsername" class="form-card" data-testid="username-form">
            <h3>Skift brugernavn</h3>
            <label for="new-username">Nyt brugernavn</label>
            <input id="new-username" v-model.trim="usernameForm.newUsername" data-testid="input-new-username" />
            <small class="muted">Din profil bliver: {{ origin }}/{{ usernameForm.newUsername || 'brugernavn' }}</small>
            <span class="error" v-if="usernameErrors.newusername" data-testid="error-new-username">{{ usernameErrors.newusername }}</span>

            <label for="username-current-password">Nuværende password</label>
            <input id="username-current-password" v-model="usernameForm.currentPassword" type="password" autocomplete="current-password" data-testid="input-username-current-password" />
            <span class="error" v-if="usernameErrors.currentpassword">{{ usernameErrors.currentpassword }}</span>

            <button type="submit" class="btn btn-primary" :disabled="savingUsername" data-testid="submit-username">GEM BRUGERNAVN</button>
            <p v-if="usernameError" class="error" data-testid="username-error">{{ usernameError }}</p>
            <p v-if="usernameSuccess" class="success" data-testid="username-success">{{ usernameSuccess }}</p>
          </form>

          <form @submit.prevent="changePassword" class="form-card" data-testid="password-form">
            <h3>Skift password</h3>
            <label for="password-current">Nuværende password</label>
            <input id="password-current" v-model="passwordForm.currentPassword" type="password" autocomplete="current-password" data-testid="input-current-password" />
            <span class="error" v-if="passwordErrors.currentpassword">{{ passwordErrors.currentpassword }}</span>

            <label for="password-new">Nyt password</label>
            <input id="password-new" v-model="passwordForm.newPassword" type="password" autocomplete="new-password" data-testid="input-new-password" />
            <small class="muted">Mindst 6 tegn</small>
            <span class="error" v-if="passwordErrors.newpassword" data-testid="error-new-password">{{ passwordErrors.newpassword }}</span>

            <label for="password-confirm">Gentag nyt password</label>
            <input id="password-confirm" v-model="passwordForm.confirmPassword" type="password" autocomplete="new-password" data-testid="input-confirm-password" />
            <span class="error" v-if="passwordErrors.confirmpassword" data-testid="error-confirm-password">{{ passwordErrors.confirmpassword }}</span>

            <button type="submit" class="btn btn-primary" :disabled="savingPassword" data-testid="submit-password">GEM PASSWORD</button>
            <p v-if="passwordError" class="error" data-testid="password-error">{{ passwordError }}</p>
            <p v-if="passwordSuccess" class="success" data-testid="password-success">{{ passwordSuccess }}</p>
          </form>
        </div>

        <div class="form-card">
          <h3>Truck</h3>
          <p data-testid="profile-truck">{{ player.truckName }}</p>
          <p><b>Medlem siden:</b> {{ formatDate(player.createdAt) }}</p>
        </div>

        <div class="form-card">
          <h3>Statistik</h3>
          <div class="stats">
            <div class="stat"><b data-testid="profile-score">{{ formatNumber(player.score) }}</b>Score</div>
            <div class="stat"><b>{{ player.matchesPlayed }}</b>Kampe</div>
            <div class="stat"><b>{{ Math.round(player.winRate) }}%</b>Win rate</div>
            <div class="stat"><b>{{ player.wins }} / {{ player.losses }}</b>Sejre / nederlag</div>
            <div class="stat"><b>{{ formatNumber(player.hitsLanded) }}</b>Hits</div>
          </div>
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
