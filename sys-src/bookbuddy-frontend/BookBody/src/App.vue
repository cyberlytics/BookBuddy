<script setup lang="ts"></script>

<template>
  <h1>Book Body</h1>
  <p><strong>Current route path:</strong> {{ $route.fullPath }}</p>
  <nav>
    <RouterLink to="/">Alle</RouterLink>
    <RouterLink to="/borrowed">Ausgeliehen</RouterLink>
    <RouterLink to="/own">Meine Bücher</RouterLink>
    <RouterLink to="/profil">Mein Profil</RouterLink>
  </nav>
  <main>
    <RouterView />
  </main>
</template>

<style scoped></style>
