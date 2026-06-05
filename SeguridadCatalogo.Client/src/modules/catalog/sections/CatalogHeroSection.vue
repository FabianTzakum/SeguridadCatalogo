<template>
  <section class="catalog-hero">
    <div class="container catalog-hero__inner">
      <div class="catalog-hero__content">
        <h1>
          Nuestros <span>productos</span>
        </h1>

        <p>
          Equipos de alta calidad para soluciones inteligentes
        </p>

        <nav class="catalog-hero__breadcrumb" aria-label="Breadcrumb">
          <a href="/">Inicio</a>
          <span>›</span>
          <strong>Productos</strong>
        </nav>
      </div>

      <!-- <div class="catalog-hero__visual" aria-hidden="true">
        <span class="catalog-hero__camera catalog-hero__camera--left"></span>
        <span class="catalog-hero__panel"></span>
        <span class="catalog-hero__camera catalog-hero__camera--right"></span>
      </div> -->
    </div>
  </section>
</template>

<style scoped>
.catalog-hero {
  position: relative;
  overflow: hidden;
  min-height: 220px;
  background:
    linear-gradient(
      90deg,
      rgba(3, 17, 31, 0.98) 0%,
      rgba(3, 17, 31, 0.86) 38%,
      rgba(3, 17, 31, 0.22) 100%
    ),
    url("https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=1900&q=82") center / cover;
  color: #ffffff;
}

.catalog-hero__inner {
  position: relative;
  min-height: 220px;
  display: grid;
  grid-template-columns: minmax(0, 0.9fr) minmax(360px, 0.8fr);
  align-items: center;
  gap: 2rem;
}

.catalog-hero__content {
  position: relative;
  z-index: 2;
}

.catalog-hero h1 {
  margin: 0;
  color: #ffffff;
  font-size: clamp(2.4rem, 4.2vw, 4rem);
  line-height: 1;
  letter-spacing: -0.055em;
}

.catalog-hero h1 span {
  color: var(--color-tech);
}

.catalog-hero p {
  margin: 0.7rem 0 0;
  color: var(--color-white-soft);
  font-size: 1.12rem;
}

.catalog-hero__breadcrumb {
  display: flex;
  align-items: center;
  gap: 0.45rem;
  margin-top: 1rem;
  color: var(--color-white-soft);
  font-size: 0.9rem;
}

.catalog-hero__breadcrumb a {
  color: rgba(255, 255, 255, 0.86);
}

.catalog-hero__breadcrumb a:hover {
  color: #ffffff;
}

.catalog-hero__breadcrumb strong {
  color: #ffffff;
}

.catalog-hero__visual {
  position: relative;
  z-index: 1;
  min-height: 185px;
}

.catalog-hero__panel {
  position: absolute;
  top: 12px;
  left: 18%;
  width: 330px;
  height: 165px;
  border: 5px solid rgba(255, 255, 255, 0.86);
  border-radius: 14px;
  background:
    repeating-linear-gradient(90deg, transparent 0 78px, rgba(255, 255, 255, 0.65) 79px 82px),
    repeating-linear-gradient(0deg, transparent 0 48px, rgba(255, 255, 255, 0.6) 49px 52px),
    linear-gradient(135deg, var(--color-brand-900), var(--color-primary) 45%, var(--color-brand-800));
  box-shadow: 0 24px 42px rgba(0, 0, 0, 0.24);
  transform: skewX(-6deg);
}

.catalog-hero__camera {
  position: absolute;
  z-index: 2;
  display: block;
  border-radius: 50%;
  background:
    radial-gradient(
      circle at center,
      var(--color-brand-950) 0 22%,
      var(--color-dark-soft) 23% 36%,
      var(--color-surface) 37% 62%,
      var(--color-border-strong) 63% 100%
    );
  filter: drop-shadow(0 18px 24px rgba(0, 0, 0, 0.25));
}

.catalog-hero__camera--left {
  width: 112px;
  height: 112px;
  left: 2%;
  top: 35px;
}

.catalog-hero__camera--right {
  width: 96px;
  height: 96px;
  right: 0;
  top: 55px;
}

@media (min-width: 640px) and (max-width: 1023px) {
  .catalog-hero__inner {
    grid-template-columns: minmax(0, 1fr) 300px;
  }

  .catalog-hero__panel {
    width: 260px;
    height: 138px;
    left: 10%;
  }

  .catalog-hero__camera--left {
    width: 92px;
    height: 92px;
  }

  .catalog-hero__camera--right {
    width: 78px;
    height: 78px;
  }
}

@media (max-width: 639px) {
  .catalog-hero {
    min-height: 285px;
    border-radius: 0 0 22px 22px;
    background:
      linear-gradient(
        90deg,
        rgba(3, 17, 31, 0.98) 0%,
        rgba(3, 17, 31, 0.92) 54%,
        rgba(3, 17, 31, 0.52) 100%
      ),
      url("https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=900&q=82") center / cover;
  }

  .catalog-hero__inner {
    min-height: 285px;
    grid-template-columns: 1fr;
  }

  .catalog-hero h1 {
    max-width: 320px;
    font-size: 2.25rem;
  }

  .catalog-hero p {
    max-width: 280px;
    font-size: 1rem;
    line-height: 1.7;
  }

  .catalog-hero__breadcrumb {
    display: none;
  }

  .catalog-hero__visual {
    position: absolute;
    right: -90px;
    bottom: 42px;
    width: 250px;
    min-height: 135px;
  }

  .catalog-hero__panel {
    width: 170px;
    height: 96px;
    left: 65px;
    top: 25px;
  }

  .catalog-hero__camera--left {
    width: 82px;
    height: 82px;
    left: 0;
    top: 35px;
  }

  .catalog-hero__camera--right {
    display: none;
  }
}
</style>