export const NavBar = {
  props: { page: String },
  template: `
    <header class="topbar">
      <div class="container nav">
        <a class="logo" href="/" data-testid="logo">
          <svg viewBox="0 0 40 40" width="34" height="34" aria-hidden="true">
            <polygon points="20,2 36,11 36,29 20,38 4,29 4,11" fill="none" stroke="#e0742f" stroke-width="2.5"/>
            <circle cx="20" cy="20" r="7" fill="none" stroke="#f3e3d1" stroke-width="2"/>
            <path d="M20 9v6M20 25v6M9 20h6M25 20h6" stroke="#f3e3d1" stroke-width="2"/>
          </svg>
          <span>TORQUE<span class="orange-text">WARS</span></span>
        </a>

        <nav class="links">
          <a href="/" :class="{ active: page === 'landing' }">HOME</a>
          <a href="/match" :class="{ active: page === 'matchCreate' || page === 'matchLive' }" data-testid="nav-match">KAMP</a>
        </nav>

        <a href="/register" class="btn btn-primary btn-sm" data-testid="nav-register">REGISTER</a>
      </div>
    </header>
  `,
};
