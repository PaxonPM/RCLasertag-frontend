import { createApp } from 'https://unpkg.com/vue@3.5.47/dist/vue.esm-browser.prod.js';
import { getSession } from './auth.js';
import { getRoute } from './router.js';
import { NavBar } from './components/NavBar.js';
import { LandingPage } from './pages/LandingPage.js';
import { RegisterPage } from './pages/RegisterPage.js';
import { ProfilePage } from './pages/ProfilePage.js';
import { LoginPage } from './pages/LoginPage.js';
import { LeaderboardPage } from './pages/LeaderboardPage.js';
import { MatchCreatePage } from './pages/MatchCreatePage.js';
import { MatchPage } from './pages/MatchPage.js';

createApp({
  components: {
    NavBar, LandingPage, RegisterPage, ProfilePage, LoginPage, LeaderboardPage,
    MatchCreatePage, MatchPage,
  },

  data() {
    return {
      route: getRoute(),
      session: getSession(),
    };
  },

  methods: {
    // Brugernavnet er skiftet: både URL'en og den gemte session er nye
    onSessionChanged() {
      this.route = getRoute();
      this.session = getSession();
    },
  },

  template: `
    <NavBar :page="route.page" :username="route.username" :session="session" />
    <main class="container">
      <LandingPage v-if="route.page === 'landing'" />
      <RegisterPage v-else-if="route.page === 'register'" />
      <LoginPage v-else-if="route.page === 'login'" />
      <LeaderboardPage v-else-if="route.page === 'leaderboard'" />
      <MatchCreatePage v-else-if="route.page === 'matchCreate'" />
      <MatchPage v-else-if="route.page === 'matchLive'" :match-id="route.matchId" />
      <ProfilePage v-else :username="route.username" @session-changed="onSessionChanged" />
    </main>
  `,
}).mount('#app');
