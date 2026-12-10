import { api, toFormErrors } from '../api.js';
import { getSession, setSession, isMe, isAdmin } from '../auth.js';
import { formatDate } from '../utils.js';
import { PlayerStats } from '../components/PlayerStats.js';
import { Avatar } from '../components/Avatar.js';
import { AvatarPicker } from '../components/AvatarPicker.js';

export const ProfilePage = {
  components: { PlayerStats, Avatar, AvatarPicker },
  props: { username: { type: String, required: true } },

  data() {
    return {
      state: 'loading', // loading | found | notFound | error
      player: null,
      origin: window.location.origin,
      session: getSession(),
      // Skift af ikon (kun på egen profil)
      avatars: [],
      choosingAvatar: false,
      savingAvatar: false,
      avatarError: '',

      // Kontoindstillinger (kun på egen profil)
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

      // Administrator: fjern bruger (kun på andres profiler)
      confirmingRemove: false,
      removing: false,
      removeError: '',
    };
    
  },

  computed: {
    // Den indloggede spiller ser sin egen profil -> vis også private oplysninger
       isOwnProfile() {
      return this.player !== null && isMe(this.player.username);
    },

    // Kun administratorer ser knappen, og aldrig på deres egen profil
    canRemoveUser() {
      return this.player !== null && isAdmin() && !isMe(this.player.username);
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

  methods: {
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

        // Hold login-sessionen i takt med det nye navn, så "MIN PROFIL" og
        // egen-profil-visningen stadig virker
        this.session = { ...this.session, username: this.player.username };
        setSession(this.session);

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

        // Administrator: fjerner brugeren og sender videre til leaderboardet,
    // hvor brugeren ikke længere står
    async removeUser() {
      this.removeError = '';
      this.removing = true;

      try {
        await api.removePlayer(this.player.username, this.session.token);
        window.location.href = '/leaderboard';
      } catch (e) {
        this.confirmingRemove = false;
        this.removing = false;
        if (e.status === 401) this.removeError = 'Din session er udløbet. Log ind igen for at fjerne brugeren.';
        else if (e.status === 404) this.removeError = 'Brugeren findes ikke længere';
        else this.removeError = toFormErrors(e, []).error;
      }
    },

    // Åbner ikon-vælgeren og henter de 8 ikoner første gang
    async toggleAvatarPicker() {
      this.avatarError = '';
      this.choosingAvatar = !this.choosingAvatar;
      if (!this.choosingAvatar || this.avatars.length) return;

      try {
        this.avatars = await api.getAvatars();
      } catch {
        this.choosingAvatar = false;
        this.avatarError = "Kunne ikke hente ikonerne fra API'en";
      }
    },

    // Et klik på et ikon gemmer det med det samme
    async chooseAvatar(avatar) {
      if (avatar === this.player.avatar) {
        this.choosingAvatar = false;
        return;
      }

      this.avatarError = '';
      this.savingAvatar = true;
      try {
        this.player = await api.setAvatar(this.player.username, this.session.token, avatar);
        this.choosingAvatar = false;
      } catch (e) {
        if (e.status === 401) this.avatarError = 'Din session er udløbet. Log ind igen for at skifte ikon.';
        else if (e.status === 0) this.avatarError = "Kunne ikke kontakte API'en";
        else this.avatarError = 'Kunne ikke gemme ikonet. Prøv igen.';
      } finally {
        this.savingAvatar = false;
      }
    },
  },

  template: `
    <section class="narrow">
      <p v-if="state === 'loading'" class="muted">Indlæser...</p>

      <template v-if="state === 'found'">
        <p class="eyebrow">PILOT PROFILE <span v-if="isOwnProfile" class="badge" data-testid="profile-own-badge">DIN PROFIL</span></p>
        <div class="profile-head">
          <Avatar :id="player.avatar" size="xl" data-testid="profile-avatar" />
          <div class="profile-head-text">
            <h1 class="display small" data-testid="profile-username">{{ player.username }}</h1>
            <button v-if="isOwnProfile" type="button" class="btn-link" @click="toggleAvatarPicker"
                    :aria-expanded="choosingAvatar ? 'true' : 'false'" data-testid="change-avatar">
              {{ choosingAvatar ? 'LUK' : 'SKIFT IKON' }}
            </button>
          </div>
        </div>
        <p class="muted">Profil-URL: <a :href="'/' + player.username">{{ origin }}/{{ player.username }}</a></p>
        <div v-if="isOwnProfile" class="actions compact">
          <a class="btn btn-primary btn-sm" :href="'/match?from=' + encodeURIComponent(player.username)" data-testid="profile-challenge">UDFORDR EN SPILLER &rarr;</a>
          <button type="button" class="btn btn-outline btn-sm" @click="toggleSettings" data-testid="profile-settings-toggle">
            {{ showSettings ? 'LUK INDSTILLINGER' : 'KONTOINDSTILLINGER' }}
          </button>
        </div>

        <div v-if="isOwnProfile && showSettings" data-testid="profile-settings">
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

        <div class="form-card" v-if="isOwnProfile && choosingAvatar" data-testid="avatar-panel">
          <h3>Vælg dit ikon</h3>
          <AvatarPicker :modelValue="player.avatar" :avatars="avatars" :disabled="savingAvatar" @update:modelValue="chooseAvatar" />
        </div>
        <p v-if="avatarError" class="error" role="alert" data-testid="avatar-error">{{ avatarError }}</p>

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

        <div class="form-card" data-testid="profile-stats">
          <h3>Statistik</h3>
          <!-- Egen profil: alt. Andre: kun sejre/nederlag, kampe og sejrsprocent -->
          <PlayerStats :stats="player" :mode="isOwnProfile ? 'detailed' : 'public'" />
          <p v-if="player.matchesPlayed === 0" class="muted">Ingen kampe spillet endnu.</p>
                    <p v-if="isOwnProfile" class="muted">Kun du kan se den detaljerede statistik.</p>
        </div>

        <div class="form-card" v-if="canRemoveUser" data-testid="admin-panel">
          <h3>Administrator</h3>
          <button v-if="!confirmingRemove" type="button" class="btn btn-danger btn-sm" @click="confirmingRemove = true" data-testid="remove-user">
            FJERN BRUGER
          </button>
          <template v-else>
            <p data-testid="remove-confirm-text">
              <b>Er du sikker?</b> {{ player.username }} bliver fjernet fra leaderboardet og kan ikke logge ind igen.
            </p>
            <div class="actions compact">
              <button type="button" class="btn btn-danger btn-sm" :disabled="removing" @click="removeUser" data-testid="confirm-remove-user">
                JA, FJERN {{ player.username }}
              </button>
              <button type="button" class="btn btn-outline btn-sm" :disabled="removing" @click="confirmingRemove = false" data-testid="cancel-remove-user">
                FORTRYD
              </button>
            </div>
          </template>
          <p v-if="removeError" class="error" role="alert" data-testid="remove-error">{{ removeError }}</p>
        </div>
      </template>
          <h3>Administrator</h3>
          <button v-if="!confirmingRemove" type="button" class="btn btn-danger btn-sm" @click="confirmingRemove = true" data-testid="remove-user">
            FJERN BRUGER
          </button>
          <template v-else>
            <p data-testid="remove-confirm-text">
              <b>Er du sikker?</b> {{ player.username }} bliver fjernet fra leaderboardet og kan ikke logge ind igen.
            </p>
            <div class="actions compact">
              <button type="button" class="btn btn-danger btn-sm" :disabled="removing" @click="removeUser" data-testid="confirm-remove-user">
                JA, FJERN {{ player.username }}
              </button>
              <button type="button" class="btn btn-outline btn-sm" :disabled="removing" @click="confirmingRemove = false" data-testid="cancel-remove-user">
                FORTRYD
              </button>
            </div>
          </template>
          <p v-if="removeError" class="error" role="alert" data-testid="remove-error">{{ removeError }}</p>
        </div>
      </template>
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