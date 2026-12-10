import { getAvatar } from '../avatars.js';

export const Avatar = {
  props: {
    id: { type: String, default: '' },
    size: { type: String, default: 'md' }, // sm, md, lg, xl
  },

  computed: {
    icon() {
      return getAvatar(this.id);
    },
  },

  template: `
    <span class="avatar" :class="'avatar-' + size" role="img" :aria-label="icon.label" :data-avatar="id"
          :style="{ background: icon.bg, color: icon.fg, '--av-bg': icon.bg }">
      <svg viewBox="0 0 48 48" aria-hidden="true" v-html="icon.svg"></svg>
    </span>
  `,
};