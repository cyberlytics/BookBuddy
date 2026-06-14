<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const mode = computed<'login' | 'register'>(() =>
  route.name === 'register' ? 'register' : 'login',
)
</script>

<template>
  <main class="auth-layout">
    <section class="auth">
      <div class="auth-intro">
        <p class="auth-brand">BookBuddy</p>

        <h1 class="auth-headline">
          <span>Leihen,</span>
          <span class="serif accent">teilen,</span>
          <span>lesen.</span>
        </h1>

        <p class="auth-lead">
          Deine digitale Bibliothek, geteilt mit deinen Freunden. Ein gemeinsamer Katalog für alle
          deine Bücher und die deiner Freunde, durchsuchbar und immer aktuell.
        </p>
      </div>

      <div class="auth-rule"></div>

      <div class="auth-auth">
        <div class="auth-toggle">
          <RouterLink to="/login" :class="{ active: mode === 'login' }"> Anmelden </RouterLink>

          <RouterLink to="/register" :class="{ active: mode === 'register' }">
            Registrieren
          </RouterLink>
        </div>

        <RouterView />
      </div>
    </section>
  </main>
</template>

<style>
/* ─── Auth ──────────────────────────────────────────────────────────────── */

.auth {
  min-height: calc(100svh - 54px);
  display: grid;
  align-content: center;
  justify-content: center;
  column-gap: clamp(44px, 4.5vw, 72px);
  grid-template-columns: minmax(0, 440px) 1.2px minmax(0, 400px);
  padding-bottom: 54px;
}

.auth-rule {
  grid-column: 2;
  background: var(--color);
}

.auth-intro {
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.auth-auth {
  display: flex;
  flex-direction: column;
  justify-content: center;
}

/* ─── Intro column ───────────────────────────────────────────────────────── */

.auth-brand {
  margin-bottom: 24px;
  font-size: 19px;
  letter-spacing: -0.04em;
  font-variation-settings: 'wght' 680;
}

.auth-headline {
  margin: 0;
  font-size: clamp(64px, 7vw, 84px);
  line-height: 0.84;
  letter-spacing: -0.05em;
  font-variation-settings: 'wght' 600;
}

.auth-headline span {
  display: block;
}

.auth-headline .serif {
  font-family: 'late-serif-variable', serif;
  font-style: italic;
  letter-spacing: -0.04em;
}

.auth-headline .accent {
  color: var(--accent);
  margin-top: 6px;
}

.auth-lead {
  margin: 24px 0 0;
  font-size: 18px;
  line-height: 1.4;
  font-variation-settings: 'wght' 460;
}

/* ─── Auth panel toggle ──────────────────────────────────────────────────── */

.auth-toggle {
  display: flex;
  gap: 26px;
  margin-bottom: 34px;
}

.auth-toggle a {
  font-size: 22px;
  line-height: 1;
  font-variation-settings: 'wght' 600;
  padding-bottom: 8px;
  border-bottom: 2px solid transparent;
}

.auth-toggle a.active {
  color: var(--accent);
  border-color: var(--accent);
  font-variation-settings: 'wght' 680;
}

/* ─── Auth forms ─────────────────────────────────────────────────────────── */

.auth-form {
  display: grid;
  gap: 22px;
}

.field {
  display: grid;
  gap: 7px;
}

.field label {
  font-size: 14px;
  font-variation-settings: 'wght' 560;
}

.field input {
  border: 0;
  border-bottom: 1.5px solid var(--color);
  border-radius: 0;
  background: transparent;
  padding: 8px 2px;
  font-family: inherit;
  font-size: 18px;
  font-variation-settings: 'wght' 500;
  color: var(--color);
}

.auth-fineprint {
  margin: 0;
  font-size: 13px;
  line-height: 1.45;
  color: color-mix(in srgb, var(--color) 58%, var(--bg));
}

.auth-submit {
  margin-top: 12px;
  padding: 15px;
  border-radius: 999px;
  background: var(--color);
  color: var(--bg);
  font-size: 18px;
  font-variation-settings: 'wght' 560;
}

/* ─── Auth mobile ───────────────────────────────────────────────────────── */

@media (max-width: 799px) {
  .auth {
    display: flex;
    flex-direction: column;
    min-height: 100svh;
    max-width: 500px;
    margin: var(--side-pad) auto;
    padding: 0;
  }

  .auth-rule {
    display: none;
  }

  .auth-auth {
    margin-top: 30px;
    border-top: 1.2px solid var(--color);
    padding-top: 30px;
  }

  .auth-form {
    gap: 15px;
  }

  .auth-toggle {
    margin-bottom: 24px;
  }

  .auth-toggle a {
    font-size: 20px;
  }
}
</style>
