import { api } from '../api.js';
import { clearSession, isMe } from '../auth.js';

export const NavBar = {
  props: {
    page: { type: String, required: true },
    username: { type: String, default: '' },
    session: { type: Object, default: null },
  },

  computed: {
    onOwnProfile() {
      return this.page === 'profile' && isMe(this.username);
    },
  },

  methods: {
    async logout() {
      const { token } = this.session;
      clearSession();
      try {
        await api.logout(token);
      } catch {}
      window.location.href = '/';
    },
  },

  template: `
    <header class="topbar">
      <div class="container nav">
        <a class="logo" href="/" data-testid="logo">
          <svg viewBox="0 0 40 40" width="34" height="34" aria-hidden="true">
            <polygon points="20,2 36,11 36,29 20,38 4,29 4,11" fill="none" stroke="#e0742f" stroke-width="2.5"/>
            <circle cx="20" cy="20" r="7" fill="none" stroke="#f3e3d1" stroke-width="2"/>
            <path d="M20 9v6M20 25v6M9 20h6M25 20h6" stroke="#f3e3d1" stroke-width="2"/>
          </svg>
          <span>RC<span class="orange-text">LaserTag</span></span>
        </a>

        <nav class="links">
          <a href="/" :class="{ active: page === 'landing' }">FORSIDE</a>
          <a href="/leaderboard" :class="{ active: page === 'leaderboard' }"
             :aria-current="page === 'leaderboard' ? 'page' : null" data-testid="nav-leaderboard">RANGLISTE</a>
          <a href="/match" :class="{ active: page === 'matchCreate' || page === 'matchLive' }" data-testid="nav-match">KAMP</a>
          <a v-if="session" :href="'/' + session.username" :class="{ active: onOwnProfile }" data-testid="nav-profile">MIN PROFIL</a>
        </nav>

        <div class="nav-actions" v-if="session">
          <button type="button" class="btn btn-outline-light btn-sm" @click="logout" data-testid="nav-logout">LOG UD</button>
        </div>
        <div class="nav-actions" v-else>
          <a href="/login" class="btn btn-outline-light btn-sm" data-testid="nav-login">LOG IND</a>
          <a href="/register" class="btn btn-primary btn-sm" data-testid="nav-register">OPRET SPILLER</a>
        </div>
      </div>
    </header>
  `,
};
