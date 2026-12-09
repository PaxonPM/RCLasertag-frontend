import { getAvatar } from '../avatars.js';

// Viser ét profilikon. size: sm | md | lg | xl
export const Avatar = {
  props: {
    id: { type: String, default: '' },
    size: { type: String, default: 'md' },
  },

  computed: {
    icon() {
      return getAvatar(this.id);
    },
  },

  // v-html er sikkert her: indholdet kommer fra den faste liste i avatars.js,
  // aldrig fra brugerinput (et ukendt id giver bare standardikonet)
  template: `
    <span class="avatar" :class="'avatar-' + size" role="img" :aria-label="icon.label" :data-avatar="id"
          :style="{ background: icon.bg, color: icon.fg, '--av-bg': icon.bg }">
      <svg viewBox="0 0 48 48" aria-hidden="true" v-html="icon.svg"></svg>
    </span>
  `,
};