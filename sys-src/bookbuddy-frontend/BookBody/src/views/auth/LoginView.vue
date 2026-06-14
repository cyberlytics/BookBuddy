<script setup lang="ts"></script>

<template>
  <form class="auth-form" novalidate>
    <div class="field">
      <label for="login-username">Benutzername</label>
      <input
        id="login-username"
        type="text"
        autocomplete="username"
        autocapitalize="none"
        spellcheck="false"
      />
    </div>

    <div class="field">
      <label for="login-password">Passwort</label>
      <input id="login-password" type="password" autocomplete="current-password" />
    </div>

    <button class="auth-submit" type="submit">Anmelden</button>
  </form>
</template>
