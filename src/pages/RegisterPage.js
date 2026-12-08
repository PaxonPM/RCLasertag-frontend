import { api, toFormErrors } from '../api.js';

export const RegisterPage = {
  data() {
    return {
      trucks: [],
      form: { username: '', email: '', password: '', truckName: '' },
      saving: false,
      errors: {}, // fejl pr. felt
      error: '',  // generel fejl
      origin: window.location.origin,
    };
  },

  async mounted() {
    try {
      this.trucks = await api.getTrucks();
    } catch {
      this.error = "Kunne ikke hente trucks fra API'en";
    }
  },

  methods: {
    async register() {
      this.errors = {};
      this.error = '';
      this.saving = true;

      try {
        const player = await api.registerPlayer(this.form);
        // Videre til den nye profil, fx /Magictouch
        window.location.href = '/' + encodeURIComponent(player.username);
      } catch (e) {
        this.handleError(e);
      } finally {
        this.saving = false;
      }
    },

    handleError(e) {
      const result = toFormErrors(e, ['username', 'email', 'password', 'truckname']);
      this.errors = result.errors;
      this.error = result.error;
    },
  },

  template: `
    <section class="narrow">
      <p class="eyebrow">JOIN THE ARENA</p>
      <h1 class="display small">CREATE <span class="orange">PILOT</span></h1>

      <form @submit.prevent="register" class="form-card" data-testid="register-form">
        <label for="username">Brugernavn</label>
        <input id="username" v-model.trim="form.username" data-testid="input-username" />
        <small class="muted">Din profil bliver: {{ origin }}/{{ form.username || 'brugernavn' }}</small>
        <span class="error" v-if="errors.username" data-testid="error-username">{{ errors.username }}</span>

        <label for="email">Email</label>
        <input id="email" v-model.trim="form.email" type="email" data-testid="input-email" />
        <span class="error" v-if="errors.email" data-testid="error-email">{{ errors.email }}</span>

        <label for="password">Password</label>
        <input id="password" v-model="form.password" type="password" autocomplete="new-password" data-testid="input-password" />
        <small class="muted">Mindst 6 tegn. Bruges når du vil ændre brugernavn eller password.</small>
        <span class="error" v-if="errors.password" data-testid="error-password">{{ errors.password }}</span>

        <label for="truck">Vælg truck</label>
        <select id="truck" v-model="form.truckName" data-testid="select-truck">
          <option value="">-- Vælg --</option>
          <option v-for="truck in trucks" :key="truck" :value="truck">{{ truck }}</option>
        </select>
        <span class="error" v-if="errors.truckname" data-testid="error-truck">{{ errors.truckname }}</span>

        <button type="submit" class="btn btn-primary" :disabled="saving" data-testid="submit-register">OPRET SPILLER &rarr;</button>
        <p v-if="error" class="error" data-testid="form-error">{{ error }}</p>
      </form>
    </section>
  `,
};
