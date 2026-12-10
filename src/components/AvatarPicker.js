import { getAvatar } from '../avatars.js';
import { Avatar } from './Avatar.js';

export const AvatarPicker = {
  components: { Avatar },

  props: {
    modelValue: { type: String, default: '' },
    avatars: { type: Array, required: true },
    disabled: { type: Boolean, default: false },
  },

  emits: ['update:modelValue'],

  methods: { label: (id) => getAvatar(id).label },

  template: `
    <div class="avatar-picker" role="radiogroup" aria-label="Vælg ikon" data-testid="avatar-picker">
      <button v-for="id in avatars" :key="id" type="button" role="radio"
              class="avatar-option" :class="{ selected: id === modelValue }"
              :aria-checked="id === modelValue ? 'true' : 'false'" :disabled="disabled"
              @click="$emit('update:modelValue', id)" :data-testid="'avatar-option-' + id">
        <Avatar :id="id" size="lg" />
        <span class="avatar-option-label">{{ label(id) }}</span>
      </button>
    </div>
  `,
};