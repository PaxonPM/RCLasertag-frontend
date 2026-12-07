import { api } from '../api.js';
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
    
    // Ikonerne er valgfrie: kan de ikke hentes, oprettes spilleren med API'ens standardikon
    try {
      this.avatars = await api.getAvatars();
      this.form.avatar = this.avatars[0] ?? '';
    } catch { /* ingen ikon-vælger */ }
  },

  methods: {
    async register() {
      this.errors = {};
      this.error = '';
      this.saving = true;

      try {
               // Intet ikon valgt (API'ens liste kunne ikke hentes) -> udelad feltet
        const { avatar, ...rest } = this.form;
        const player = await api.registerPlayer(avatar ? { ...rest, avatar } : rest);
        // Log den nye spiller ind med det samme. Fejler det, er kontoen stadig
        // oprettet - så kan spilleren bare logge ind manuelt bagefter.
        try {
          setSession(await api.login(this.form.username, this.form.password));
        } catch { /* ignoreres */ }

        // Videre til den nye profil, fx /Magictouch
        window.location.href = '/' + encodeURIComponent(player.username);
      } catch (e) {
        this.handleError(e);
      } finally {
        this.saving = false;
      }
    },

    // Oversætter API-fejl til beskeder i formularen
    handleError(e) {
      const data = e.data;

      if (e.status === 0) {
        this.error = "Kunne ikke kontakte API'en";
      }
      // 400 fra [ApiController]-validering: { errors: { Username: ["..."] } }
      else if (data?.errors) {
        const fields = ['username', 'email', 'password', 'truckname'];
        for (const [key, messages] of Object.entries(data.errors)) {
          const field = key.toLowerCase().replace(/^\$\.?/, '');
          if (fields.includes(field)) this.errors[field] = messages[0];
          else this.error = messages[0];
        }
      }
      // 409 / 400 med en tekstbesked, fx "Brugernavnet er allerede taget"
      else if (typeof data === 'string' && data.length > 0) {
        this.error = data;
      } else {
        this.error = 'Noget gik galt. Prøv igen.';
      }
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
