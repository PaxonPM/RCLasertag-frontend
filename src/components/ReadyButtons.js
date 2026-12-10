import { ref, onMounted, onUnmounted } from 'https://unpkg.com/vue@3/dist/vue.esm-browser.js';

export default {
  props: {
    matchId: { type: Number, required: true },
    player: { type: Number, required: true },
    apiBaseUrl: { type: String, required: true },
  },

  setup(props) {
    const ready = ref(false);
    const error = ref('');
    const busy = ref(false);
    const url = () => `${props.apiBaseUrl.replace(/\/$/, '')}/matches/${props.matchId}/ready`;

    async function send(path, options) {
      try {
        const response = await fetch(path, options);
        if (!response.ok) throw new Error(`HTTP ${response.status}`);
        const data = await response.json();
        ready.value = data[`player${props.player}`] === true;
        error.value = '';
      } catch (e) {
        error.value = e.message;
      }
    }

    const refresh = () => send(url());

    async function setReady() {
      busy.value = true;
      await send(`${url()}/${props.player}`, { method: 'POST' });
      busy.value = false;
    }

    let timer;
    onMounted(() => {
      refresh();
      timer = setInterval(refresh, 1000);
    });
    onUnmounted(() => clearInterval(timer));

    return { ready, error, busy, setReady };
  },

  template: `
    <div>
      <button type="button" @click="setReady" :disabled="ready || busy"
              :style="{ background: ready ? '#496534' : '#bc601f', color: 'white', border: '0', borderRadius: '8px', padding: '12px', width: '100%', marginTop: '16px', fontWeight: 'bold' }">
        {{ ready ? '✓ READY' : 'READY UP' }}
      </button>
      <small v-if="error">{{ error }}</small>
    </div>
  `,
};
