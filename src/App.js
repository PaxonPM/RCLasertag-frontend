import { createApp } from 'https://unpkg.com/vue@3/dist/vue.esm-browser.js';
import { config } from './config.js';

createApp({
  data() {
    return {
      appName: config.appName,
    };
  },
  template: `<h1>{{ appName }}</h1>`,
}).mount('#app');
