import { api, toFormErrors } from '../api.js';
import { setSession } from '../auth.js';
import { AvatarPicker } from '../components/AvatarPicker.js';

export const RegisterPage = {
  components: { AvatarPicker },

  data() {
    return {
      trucks: [],
      avatars: [],
      form: { username: '', email: '', password: '', truckName: '', avatar: '' },
      saving: false,
      errors: {},
      error: '',
      origin: window.location.origin,
    };
  },

  async mounted() {
    try {
      this.trucks = await api.getTrucks();
    } catch {
      this.error = "Kunne ikke hente trucks fra API'en";
    }

    try {
      this.avatars = await api.getAvatars();
      this.form.avatar = this.avatars[0] ?? '';
    } catch {}
  },

  methods: {
    async register() {
      this.errors = {};
      this.error = '';
      this.saving = true;

      try {
        const { avatar, ...rest } = this.form;
        const player = await api.registerPlayer(avatar ? { ...rest, avatar } : rest);
        try {
          setSession(await api.login(this.form.username, this.form.password));
        } catch {}

        window.location.href = '/' + encodeURIComponent(player.username);
      } catch (e) {
        const result = toFormErrors(e, ['username', 'email', 'password', 'truckname']);
        this.errors = result.errors;
        this.error = result.error;
      } finally {
        this.saving = false;
      }
    },
  },

  template: `
    <section class="narrow">
      <p class="eyebrow">KOM MED I ARENAEN</p>
      <h1 class="display small">OPRET <span class="orange">SPILLER</span></h1>

      <form @submit.prevent="register" class="form-card" data-testid="register-form">
        <label for="username">Brugernavn</label>
        <input id="username" v-model.trim="form.username" data-testid="input-username" />
        <small class="muted">Din profil bliver: {{ origin }}/{{ form.username || 'brugernavn' }}</small>
        <span class="error" v-if="errors.username" data-testid="error-username">{{ errors.username }}</span>

        <label for="email">Email</label>
        <input id="email" v-model.trim="form.email" type="email" data-testid="input-email" />
        <span class="error" v-if="errors.email" data-testid="error-email">{{ errors.email }}</span>

        <label for="password">Adgangskode</label>
        <input id="password" v-model="form.password" type="password" autocomplete="new-password" data-testid="input-password" />
        <small class="muted">Mindst 6 tegn</small>
        <span class="error" v-if="errors.password" data-testid="error-password">{{ errors.password }}</span>

        <div v-if="avatars.length" class="avatar-field">
          <p class="field-title">Vælg dit ikon</p>
          <AvatarPicker v-model="form.avatar" :avatars="avatars" />
        </div>
        <label for="truck">Vælg truck</label>
        <select id="truck" v-model="form.truckName" data-testid="select-truck">
          <option value="">-- Vælg --</option>
          <option v-for="truck in trucks" :key="truck" :value="truck">{{ truck }}</option>
        </select>
        <span class="error" v-if="errors.truckname" data-testid="error-truck">{{ errors.truckname }}</span>

        <button type="submit" class="btn btn-primary" :disabled="saving" data-testid="submit-register">OPRET SPILLER &rarr;</button>
        <p v-if="error" class="error" data-testid="form-error">{{ error }}</p>
      </form>

      <p class="muted">Har du allerede en konto? <a href="/login">Log ind</a></p>
    </section>
  `,
};
