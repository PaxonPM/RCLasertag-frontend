// De 8 profilikoner. Id'erne skal matche Player.AvailableAvatars i API'en
// (GET /api/avatars bestemmer hvilke ikoner der kan vælges).
//
// Ikonerne er faste SVG'er tegnet her - der kan ikke uploades egne billeder.
// 'svg' er indholdet i et 48x48 viewBox. fg-farven bruges via currentColor, og
// "cut"-elementer udstanses med baggrundsfarven (var(--av-bg)).
const cut = 'fill="var(--av-bg)"';

export const AVATARS = {
  flame: {
    label: 'Flamme',
    bg: '#e0742f',
    fg: '#fff6e6',
    svg: `<path fill="currentColor" d="M24 4c1 8 10 12 10 23a10 10 0 0 1-20 0c0-6 3-9 5-13 1 3 2 4 3 5 1-5 1-9 2-15z"/>
          <path ${cut} d="M24 26c1 3 4 5 4 8a4 4 0 0 1-8 0c0-3 3-5 4-8z"/>`,
  },
  bolt: {
    label: 'Lyn',
    bg: '#f3d9b4',
    fg: '#c25a1f',
    svg: `<path fill="currentColor" d="M28 3 11 27h10l-3 18 19-26H26z"/>`,
  },
  skull: {
    label: 'Kranie',
    bg: '#2b1f18',
    fg: '#f3e3d1',
    svg: `<path fill="currentColor" d="M24 5c-10 0-15 7-15 15 0 5 2 8 5 10v8h6v-4h2v4h4v-4h2v4h6v-8c3-2 5-5 5-10 0-8-5-15-15-15z"/>
          <circle ${cut} cx="17.5" cy="21" r="4"/><circle ${cut} cx="30.5" cy="21" r="4"/>
          <path ${cut} d="M24 26l-2.5 5h5z"/>`,
  },
  crown: {
    label: 'Krone',
    bg: '#7a6250',
    fg: '#f2c14e',
    svg: `<path fill="currentColor" d="M6 35 4 14l11 8 9-14 9 14 11-8-2 21z"/>
          <rect fill="currentColor" x="7" y="38" width="34" height="5" rx="1.5"/>`,
  },
  wrench: {
    label: 'Skruenøgle',
    bg: '#4a3f38',
    fg: '#e0742f',
    svg: `<g transform="rotate(45 24 24)">
            <rect fill="currentColor" x="20.5" y="16" width="7" height="29" rx="3.5"/>
            <circle fill="currentColor" cx="24" cy="13" r="10"/>
            <rect ${cut} x="20.5" y="0" width="7" height="12"/>
          </g>`,
  },
  target: {
    label: 'Sigtekorn',
    bg: '#4f6b3a',
    fg: '#f3e3d1',
    svg: `<circle cx="24" cy="24" r="16" fill="none" stroke="currentColor" stroke-width="3"/>
          <circle cx="24" cy="24" r="8" fill="none" stroke="currentColor" stroke-width="3"/>
          <circle fill="currentColor" cx="24" cy="24" r="2.5"/>
          <path d="M24 3v10M24 35v10M3 24h10M35 24h10" stroke="currentColor" stroke-width="3" stroke-linecap="round"/>`,
  },
  tire: {
    label: 'Dæk',
    bg: '#d9b98c',
    fg: '#2b1f18',
    svg: `<circle fill="currentColor" cx="24" cy="24" r="19"/>
          <circle cx="24" cy="24" r="19" fill="none" stroke="#d9b98c" stroke-width="3" stroke-dasharray="3 5.5"/>
          <circle ${cut} cx="24" cy="24" r="10"/>
          <circle fill="currentColor" cx="24" cy="24" r="3.5"/>
          <path d="M24 14v20M14 24h20" stroke="currentColor" stroke-width="2.5"/>`,
  },
  cactus: {
    label: 'Kaktus',
    bg: '#c9d6a8',
    fg: '#3d5a2a',
    svg: `<path d="M24.5 10v29" stroke="currentColor" stroke-width="10" stroke-linecap="round"/>
          <path d="M19 28h-6v-8M30 23h6v-9" fill="none" stroke="currentColor" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/>
          <rect fill="currentColor" x="8" y="41" width="33" height="3.5" rx="1.75"/>`,
  },
};

// Ukendte id'er (fx hvis API'en får et nyt ikon før frontenden) falder tilbage til det første
export const DEFAULT_AVATAR = 'flame';

export const getAvatar = (id) => AVATARS[id] ?? AVATARS[DEFAULT_AVATAR];
