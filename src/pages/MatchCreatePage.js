import { api } from '../api.js';

// Formular: dit brugernavn + modstanderens brugernavn -> opretter kampen
export const MatchCreatePage = {
  data() {
    // /match?from=frederik udfylder dit brugernavn (bruges af knappen på profilen)
    const from = new URLSearchParams(window.location.search).get('from') ?? '';
    return {
      form: { inviter: from, opponent: '' },
      saving: false,
      error: '',
    };
  },

  methods: {
    async createMatch() {
      this.error = '';

      if (!this.form.inviter || !this.form.opponent) {
        this.error = 'Udfyld begge brugernavne';
        return;
      }

      this.saving = true;
      try {
        const match = await api.createMatch(this.form.inviter, this.form.opponent);
        window.location.href = '/match/' + match.id;
      } catch (e) {
        if (e.status === 0) this.error = "Kunne ikke kontakte API'en";
        // 404 "Spilleren ... findes ikke" / 400 "Du kan ikke spille mod dig selv"
        else if (typeof e.data === 'string' && e.data.length > 0) this.error = e.data;
        else this.error = 'Noget gik galt. Prøv igen.';
      } finally {
        this.saving = false;
      }
    },
  },

  template: `
    <section class="narrow">
      <p class="eyebrow">ENTER THE ARENA</p>
      <h1 class="display small">START <span class="orange">KAMP</span></h1>

      <form @submit.prevent="createMatch" class="form-card" data-testid="match-form">
        <label for="inviter">Dit brugernavn</label>
        <input id="inviter" v-model.trim="form.inviter" data-testid="input-inviter" />
        <small class="muted">Du kører bil 1 (Pi 1)</small>

        <label for="opponent">Modstanderens brugernavn</label>
        <input id="opponent" v-model.trim="form.opponent" data-testid="input-opponent" />
        <small class="muted">Modstanderen kører bil 2 (Pi 2)</small>

        <button type="submit" class="btn btn-primary" :disabled="saving" data-testid="submit-match">OPRET KAMP &rarr;</button>
        <p v-if="error" class="error" data-testid="match-error">{{ error }}</p>
      </form>
    </section>
  `,
};
