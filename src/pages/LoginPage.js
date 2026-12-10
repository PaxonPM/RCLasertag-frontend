import { api } from '../api.js';
import { getSession, setSession } from '../auth.js';

export const LoginPage = {
  data() {
    return {
      form: { username: '', password: '' },
      saving: false,
      error: '',
      expired: new URLSearchParams(window.location.search).has('expired'),
    };
  },

  mounted() {
    const session = getSession();
    if (session) {
      window.location.replace('/' + encodeURIComponent(session.username));
      return;
    }
    this.$refs.username.focus();
  },

  methods: {
    async login() {
      this.error = '';
      this.saving = true;

      try {
        const session = await api.login(this.form.username, this.form.password);
        setSession(session);
        window.location.href = '/' + encodeURIComponent(session.username);
      } catch (e) {
        this.form.password = '';
        if (e.status === 0) this.error = "Kunne ikke kontakte API'en";
        else if (e.status === 401) this.error = 'Forkert brugernavn eller adgangskode. Prøv igen.';
        else this.error = 'Noget gik galt. Prøv igen.';
        this.$refs.password.focus();
      } finally {
        this.saving = false;
      }
    },
  },

  template: `
    <section class="narrow">
      <p class="eyebrow">VELKOMMEN TILBAGE</p>
      <h1 class="display small">LOG <span class="orange">IND</span></h1>

      <p v-if="expired" class="error" role="alert" data-testid="login-expired">Dit login er udløbet. Log ind igen.</p>

      <form @submit.prevent="login" class="form-card" data-testid="login-form">
        <label for="login-username">Brugernavn</label>
        <input id="login-username" ref="username" v-model.trim="form.username" required
               autocomplete="username" autocapitalize="none" spellcheck="false"
               @input="error = ''" data-testid="input-login-username" />

        <label for="login-password">Adgangskode</label>
        <input id="login-password" ref="password" v-model="form.password" type="password" required
               autocomplete="current-password" @input="error = ''" data-testid="input-login-password" />

        <button type="submit" class="btn btn-primary" :disabled="saving" data-testid="submit-login">LOG IND &rarr;</button>
        <p v-if="error" class="error" role="alert" data-testid="login-error">{{ error }}</p>
      </form>

      <p class="muted">Ingen konto? <a href="/register">Opret en spiller</a></p>
    </section>
  `,
};
