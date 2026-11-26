import { createApp } from 'https://unpkg.com/vue@3/dist/vue.esm-browser.js';
import { config } from './config.js';
import { getRoute } from './router.js';
import { NavBar } from './components/NavBar.js';
import { LandingPage } from './pages/LandingPage.js';
import { RegisterPage } from './pages/RegisterPage.js';
import { ProfilePage } from './pages/ProfilePage.js';

createApp({
  components: { NavBar, LandingPage, RegisterPage, ProfilePage },

  data() {
    return {
      appName: config.appName,
      route: getRoute(),
    };
  },

  mounted() {
    document.title = this.appName;
  },

  template: `
    <NavBar :page="route.page" />
    <main class="container">
      <LandingPage v-if="route.page === 'landing'" />
      <RegisterPage v-else-if="route.page === 'register'" />
      <ProfilePage v-else :username="route.username" />
    </main>
  `,
}).mount('#app');
