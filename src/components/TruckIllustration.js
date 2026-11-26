export const TruckIllustration = {
  data() {
    return { wheels: [170, 470] };
  },
  template: `
    <svg class="truck" viewBox="0 0 620 440" aria-hidden="true">
      <defs>
        <linearGradient id="laser" x1="0" x2="1">
          <stop offset="0" stop-color="#ff6a1a"/>
          <stop offset="1" stop-color="#ff6a1a" stop-opacity="0"/>
        </linearGradient>
      </defs>
      <ellipse cx="320" cy="420" rx="260" ry="16" fill="#7a4a25" opacity=".22"/>
      <rect x="458" y="63" width="162" height="4" rx="2" fill="url(#laser)"/>
      <rect x="300" y="58" width="155" height="14" rx="5" fill="#3a2a20"/>
      <rect x="448" y="59" width="16" height="12" rx="3" fill="#ff6a1a"/>
      <rect x="265" y="52" width="70" height="40" rx="8" fill="#3a2a20"/>
      <ellipse cx="300" cy="47" rx="22" ry="7" fill="none" stroke="#e0742f" stroke-width="5"/>
      <path d="M225 162 L262 92 L385 92 L440 162 Z" fill="#f3d9b4"/>
      <path d="M270 154 L290 106 L372 106 L410 154 Z" fill="#3a2a20"/>
      <path d="M80 178 Q80 158 102 158 L530 158 Q566 160 574 192 L574 242 L80 242 Z" fill="#f3d9b4"/>
      <rect x="80" y="202" width="494" height="9" fill="#e0742f"/>
      <rect x="80" y="214" width="494" height="6" fill="#c25a1f"/>
      <text x="318" y="196" font-family="Sora, sans-serif" font-weight="800" font-size="34" fill="#2b1f18">07</text>
      <rect x="560" y="170" width="14" height="8" rx="2" fill="#fff6e6"/>
      <rect x="66" y="240" width="524" height="20" rx="6" fill="#2b1f18"/>
      <g v-for="cx in wheels" :key="cx">
        <path :d="'M' + (cx - 102) + ' 262 Q' + (cx - 96) + ' 198 ' + cx + ' 198 Q' + (cx + 96) + ' 198 ' + (cx + 102) + ' 262 Z'" fill="#3a2a20"/>
        <circle :cx="cx" cy="332" r="82" fill="#2b2522"/>
        <circle :cx="cx" cy="332" r="78" fill="none" stroke="#1d1815" stroke-width="9" stroke-dasharray="13 8"/>
        <circle :cx="cx" cy="332" r="46" fill="#4a3f38" stroke="#e0742f" stroke-width="5"/>
        <path :d="'M' + cx + ' 296 L' + cx + ' 368 M' + (cx - 36) + ' 332 L' + (cx + 36) + ' 332'" stroke="#6b5c52" stroke-width="7"/>
        <circle :cx="cx" cy="332" r="11" fill="#d8c3a8"/>
      </g>
    </svg>
  `,
};
