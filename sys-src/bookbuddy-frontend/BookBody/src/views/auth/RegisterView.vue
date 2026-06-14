<script setup lang="ts"></script>

<template>
  <form class="auth-form" novalidate>
    <div class="field">
      <label for="reg-username">Benutzername</label>
      <input
        id="reg-username"
        type="text"
        autocomplete="username"
        autocapitalize="none"
        spellcheck="false"
      />
    </div>

    <div class="field">
      <label for="reg-password">Passwort</label>
      <input id="reg-password" type="password" autocomplete="new-password" />
    </div>

    <div class="field">
      <label for="reg-confirm">Passwort bestätigen</label>
      <input id="reg-confirm" type="password" autocomplete="new-password" />
    </div>

    <button class="auth-submit" type="submit">Konto erstellen</button>

    <p class="auth-fineprint">
      Bitte beachte, dass sich dein Benutzername nach der Kontoerstellung nicht mehr ändern lässt.
    </p>
  </form>
</template>
