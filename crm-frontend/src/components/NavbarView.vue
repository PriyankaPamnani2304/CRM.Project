<template>
  <nav v-if="isLoggedIn" class="app-navbar">
    <router-link class="app-navbar__brand" to="/dashboard">CRM</router-link>

    <button
      class="app-navbar__toggle"
      type="button"
      :aria-expanded="isMenuOpen.toString()"
      aria-label="Toggle navigation"
      @click="toggleMenu"
    >
      <span class="app-navbar__toggle-bar"></span>
      <span class="app-navbar__toggle-bar"></span>
      <span class="app-navbar__toggle-bar"></span>
    </button>

    <div
      class="app-navbar__menu"
      :class="{ 'app-navbar__menu--open': isMenuOpen }"
    >
      <!-- Navigation links -->
      <ul class="app-navbar__list">
        <li class="app-navbar__item">
          <router-link class="app-navbar__link" to="/dashboard">Dashboard</router-link>
        </li>
        <li class="app-navbar__item">
          <router-link class="app-navbar__link" to="/customerlist">Customers</router-link>
        </li>
        <li class="app-navbar__item">
          <router-link class="app-navbar__link" to="/contactlist">Contacts</router-link>
        </li>
        <li class="app-navbar__item">
          <router-link class="app-navbar__link" to="/notelist">Notes</router-link>
        </li>
      </ul>

      <!-- USER SECTION with dropdown -->
      <div class="app-navbar__user-section" v-click-outside="closeDropdown">
        <div class="app-navbar__avatar">
          <svg
            xmlns="http://www.w3.org/2000/svg"
            width="20" height="20"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            stroke-linecap="round"
            stroke-linejoin="round"
          >
            <circle cx="12" cy="8" r="4" />
            <path d="M4 20c0-4 3.6-7 8-7s8 3 8 7" />
          </svg>
        </div>

        <button class="app-navbar__user-toggle" @click="toggleDropdown">
          <span class="app-navbar__user-name">{{ user?.name }}</span>
          <svg
            class="app-navbar__chevron"
            :class="{ 'app-navbar__chevron--open': isDropdownOpen }"
            xmlns="http://www.w3.org/2000/svg"
            width="14" height="14"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            stroke-width="2.5"
            stroke-linecap="round"
            stroke-linejoin="round"
          >
            <polyline points="6 9 12 15 18 9" />
          </svg>
        </button>

        <!-- Dropdown menu -->
        <div
          class="app-navbar__dropdown"
          :class="{ 'app-navbar__dropdown--open': isDropdownOpen }"
        >
          <div class="app-navbar__dropdown-role">
            <span class="app-navbar__role-label">Role</span>
            <span class="app-navbar__role-badge">{{ user?.role }}</span>
          </div>
          <hr class="app-navbar__dropdown-divider" />
          <button class="app-navbar__logout" @click="handleLogout">
            <svg
              xmlns="http://www.w3.org/2000/svg"
              width="15" height="15"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              stroke-width="2"
              stroke-linecap="round"
              stroke-linejoin="round"
            >
              <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4" />
              <polyline points="16 17 21 12 16 7" />
              <line x1="21" y1="12" x2="9" y2="12" />
            </svg>
            Logout
          </button>
        </div>
      </div>
    </div>
  </nav>
</template>

<script>
export default {
  directives: {
    clickOutside: {
      mounted(el, binding) {
        el._clickOutsideHandler = (event) => {
          if (!el.contains(event.target)) binding.value();
        };
        document.addEventListener("click", el._clickOutsideHandler);
      },
      unmounted(el) {
        document.removeEventListener("click", el._clickOutsideHandler);
      },
    },
  },
  data() {
    return {
      isMenuOpen: false,
      isDropdownOpen: false,
    };
  },
  computed: {
    isLoggedIn() {
      return !!this.$store.state.token;
    },
    user() {
      return this.$store.state.user;
    },
  },
  methods: {
    toggleMenu() {
      this.isMenuOpen = !this.isMenuOpen;
    },
    closeMenu() {
      this.isMenuOpen = false;
    },
    toggleDropdown() {
      this.isDropdownOpen = !this.isDropdownOpen;
    },
    closeDropdown() {
      this.isDropdownOpen = false;
    },
    handleLogout() {
      localStorage.removeItem("token");
      this.$store.commit("logout");
      this.$router.push("/login");
      this.closeMenu();
      this.closeDropdown();
    },
  },
};
</script>

<style scoped lang="scss">
@use "../assets/scss/variable" as var;

/* ===================== */
/* CSS VARIABLES         */
/* ===================== */
.app-navbar {
  --nav-white-full:   rgba(255, 255, 255, 1);
  --nav-white-mid:    rgba(255, 255, 255, 0.85);
  --nav-white-dim:    rgba(255, 255, 255, 0.55);
  --nav-white-faint:  rgba(255, 255, 255, 0.15);
  --nav-white-border: rgba(255, 255, 255, 0.3);
  --nav-white-hover:  rgba(255, 255, 255, 0.08);

  position: sticky;
  top: 0;
  z-index: 1000;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.75rem 1.5rem;
  background-color: var.$primary;
  color: var.$light;
  font-weight: 500;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
  border-radius: var.$border-radius;
}

/* ===================== */
/* BRAND                 */
/* ===================== */
.app-navbar__brand {
  font-size: 1.35rem;
  font-weight: 600;
  letter-spacing: 0.08em;
  text-transform: uppercase;
  color: var.$light;
  text-decoration: none;
  margin-right: 2rem;
  flex-shrink: 0;
}

/* ===================== */
/* MOBILE TOGGLE         */
/* ===================== */
.app-navbar__toggle {
  display: flex;
  flex-direction: column;
  justify-content: center;
  gap: 0.2rem;
  width: 2.5rem;
  height: 2.5rem;
  border-radius: 0.35rem;
  border: 1px solid var(--nav-white-border);
  background: transparent;
  cursor: pointer;
  padding: 0.4rem;
}

.app-navbar__toggle-bar {
  width: 100%;
  height: 2px;
  background-color: var.$light;
  border-radius: 999px;
}

/* ===================== */
/* MENU                  */
/* ===================== */
.app-navbar__menu {
  position: absolute;
  top: 100%;
  left: 0;
  right: 0;
  background-color: var.$primary;
  max-height: 0;
  overflow: hidden;
  opacity: 0;
  transform: translateY(-5px);
  transition: all 0.25s ease;
}

.app-navbar__menu--open {
  max-height: 24rem;
  opacity: 1;
  transform: translateY(0);
}

/* ===================== */
/* NAV LIST              */
/* ===================== */
.app-navbar__list {
  list-style: none;
  margin: 0;
  padding: 0.75rem 1rem 0.5rem;
  display: flex;
  flex-direction: column;
  gap: 0;
}

/* ===================== */
/* NAV LINKS             */
/* ===================== */
.app-navbar__link {
  display: block;
  color: var(--nav-white-dim);
  padding: 0.65rem 0.75rem;
  text-decoration: none;
  font-size: 0.95rem;
  font-weight: 400;
  letter-spacing: 0.02em;
  border-left: 3px solid transparent; /* mobile: left accent */
  border-bottom: none;
  transition: color 0.2s ease, border-color 0.2s ease, background 0.2s ease;

  &:hover {
    color: var(--nav-white-mid);
    background: var(--nav-white-hover);
  }

  &.router-link-active,
  &.router-link-exact-active {
    color: var(--nav-white-full);
    font-weight: 600;
    border-left: 3px solid var(--nav-white-full);
    background: var(--nav-white-hover);
  }

  /* Desktop overrides nested here — no duplicate block needed */
  @media (min-width: 992px) {
    display: flex;
    align-items: center;
    padding: 0.5rem 0.8rem;
    border-left: none;
    border-bottom: 2px solid transparent;
    background: transparent !important;

    &:hover {
      color: var(--nav-white-mid);
      background: transparent !important;
    }

    &.router-link-active,
    &.router-link-exact-active {
      color: var(--nav-white-full);
      font-weight: 600;
      border-left: none;
      border-bottom: 2px solid var(--nav-white-full);
      background: transparent !important;
    }
  }
}

/* ===================== */
/* USER SECTION          */
/* ===================== */
.app-navbar__user-section {
  position: relative;
  display: flex;
  align-items: center;
  gap: 0.55rem;
  margin-left: 0;                /* reset on mobile */
  padding: 0.75rem 1rem;
  border-top: 1px solid var(--nav-white-border); /* top divider on mobile */
  border-left: none;

  @media (min-width: 992px) {
    margin-left: auto;
    padding: 0 0 0 0.9rem;
    border-top: none;
    border-left: 1px solid var(--nav-white-border);
  }
}

/* ===================== */
/* AVATAR                */
/* ===================== */
.app-navbar__avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  border: 2px solid var(--nav-white-border);
  background: var(--nav-white-faint);
  display: flex;
  align-items: center;
  justify-content: center;
  color: var.$light;
  flex-shrink: 0;
}

/* ===================== */
/* USER TOGGLE BUTTON    */
/* ===================== */
.app-navbar__user-toggle {
  display: flex;
  align-items: center;
  gap: 0.35rem;
  background: none;
  border: none;
  color: var.$light;
  cursor: pointer;
  padding: 0.25rem 0.4rem;
  border-radius: 0.4rem;
  transition: background 0.2s ease;

  &:hover {
    background: var(--nav-white-faint);
  }
}

.app-navbar__user-name {
  font-weight: 500;
  font-size: 0.95rem;
  white-space: nowrap;
}

.app-navbar__chevron {
  transition: transform 0.2s ease;
  opacity: 0.85;
  flex-shrink: 0;

  &--open {
    transform: rotate(180deg);
  }
}

/* ===================== */
/* DROPDOWN              */
/* ===================== */
.app-navbar__dropdown {
  position: absolute;
  top: calc(100% + 0.6rem);
  right: 0;
  min-width: 180px;
  background: #ffffff;
  color: #1e293b;
  border-radius: 0.6rem;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.14);
  padding: 0.5rem;
  opacity: 0;
  pointer-events: none;
  transform: translateY(-6px);
  transition: opacity 0.2s ease, transform 0.2s ease;
  z-index: 999;

  &--open {
    opacity: 1;
    pointer-events: all;
    transform: translateY(0);
  }
}

.app-navbar__dropdown-role {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.5rem 0.6rem;
  gap: 0.5rem;
}

.app-navbar__role-label {
  font-size: 0.82rem;
  color: #64748b;
  font-weight: 500;
}

.app-navbar__role-badge {
  font-size: 0.75rem;
  font-weight: 600;
  background: #dbeafe;
  color: #1d4ed8;
  padding: 0.15rem 0.55rem;
  border-radius: 999px;
  text-transform: capitalize;
}

.app-navbar__dropdown-divider {
  border: none;
  border-top: 1px solid #f1f5f9;
  margin: 0.3rem 0;
}

.app-navbar__logout {
  width: 100%;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 0.6rem;
  background: none;
  border: none;
  color: #ef4444;
  font-size: 0.9rem;
  font-weight: 500;
  cursor: pointer;
  border-radius: 0.4rem;
  text-align: left;
  transition: background 0.15s ease;

  &:hover {
    background: #fef2f2;
  }
}

/* ===================== */
/* DESKTOP               */
/* ===================== */
@media (min-width: 992px) {
  .app-navbar__toggle {
    display: none;
  }

  .app-navbar__menu {
    position: static;
    max-height: none;
    opacity: 1;
    transform: none;
    background: transparent;
    overflow: visible;
    display: flex;
    align-items: center;
    width: 100%;
  }

  .app-navbar__list {
    flex-direction: row;
    gap: 1rem;
    padding: 0;
    align-items: center;
  }
}
</style>