<template>
  <main class="not-found">
    <section class="not-found__card">
      <p>404</p>
      <h1>Página no encontrada</h1>
      <span>La ruta que intentas abrir no existe o cambió de ubicación.</span>

      <RouterLink to="/">
        Volver al inicio
      </RouterLink>
    </section>
  </main>
</template>

<style scoped>
.not-found {
  min-height: 70vh;
  display: grid;
  place-items: center;
  padding: 40px 20px;
}

.not-found__card {
  width: min(100%, 520px);
  padding: 32px;
  display: grid;
  justify-items: center;
  gap: 12px;
  border-radius: 28px;
  background: #ffffff;
  box-shadow: 0 28px 70px rgba(16, 24, 40, 0.12);
  text-align: center;
}

.not-found p {
  margin: 0;
  color: #b42318;
  font-weight: 900;
  letter-spacing: 0.12em;
}

.not-found h1 {
  margin: 0;
  color: #101828;
  font-size: clamp(2rem, 5vw, 3.4rem);
  letter-spacing: -0.06em;
}

.not-found span {
  color: #667085;
  line-height: 1.6;
}

.not-found a {
  min-height: 44px;
  margin-top: 8px;
  padding: 0 18px;
  display: inline-flex;
  align-items: center;
  border-radius: 999px;
  color: #ffffff;
  background: #101828;
  font-weight: 900;
}
</style>
