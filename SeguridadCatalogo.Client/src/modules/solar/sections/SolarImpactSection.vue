<template>
  <section class="solar-impact">
    <div class="solar-impact__earth" aria-hidden="true"></div>

    <div class="container solar-impact__grid">
      <div class="solar-impact__content">
        <span>Impacto real</span>

        <h2>
          La energía solar ya está transformando el mundo
        </h2>

        <p>
          Miles de personas y empresas ya están ahorrando y generando un impacto positivo.
        </p>

        <a href="#contacto">
          Quiero mi sistema solar
          <span>→</span>
        </a>
      </div>

      <div class="solar-impact__cards">
        <SolarImpactCard
          v-for="item in impactStats"
          :key="item.value"
          :icon="item.icon"
          :value="item.value"
          :label="item.label"
        />
      </div>
    </div>
  </section>
</template>

<script setup>
import SolarImpactCard from "@/modules/solar/components/SolarImpactCard.vue"
import { impactStats } from "@/modules/solar/data/solar.static"
</script>

<style scoped>
.solar-impact {
  position: relative;
  overflow: hidden;
  padding: 4.2rem 0;
  background:
    radial-gradient(circle at bottom right, rgba(29, 102, 255, 0.25), transparent 30%),
    #020d24;
  color: #ffffff;
}

.solar-impact__earth {
  position: absolute;
  right: -120px;
  bottom: -220px;
  width: 540px;
  height: 540px;
  border-radius: 50%;
  background:
    radial-gradient(circle at 38% 32%, rgba(79, 210, 142, 0.9), transparent 6%),
    radial-gradient(circle at 58% 42%, rgba(79, 210, 142, 0.72), transparent 9%),
    radial-gradient(circle at 45% 58%, rgba(79, 210, 142, 0.72), transparent 7%),
    radial-gradient(circle at 50% 50%, #2f82db 0%, #0b3c80 42%, #041a3d 70%);
  opacity: 0.72;
  filter: blur(0.2px);
}

.solar-impact__grid {
  position: relative;
  z-index: 2;
  display: grid;
  grid-template-columns: 330px minmax(0, 1fr);
  gap: 3rem;
  align-items: center;
}

.solar-impact__content span {
  color: #10e66d;
  font-size: 0.78rem;
  font-weight: 950;
  letter-spacing: 0.06em;
  text-transform: uppercase;
}

.solar-impact__content h2 {
  margin: 0.75rem 0 0;
  color: #ffffff;
  font-size: clamp(2rem, 3.4vw, 3.2rem);
  line-height: 1.08;
  letter-spacing: -0.055em;
}

.solar-impact__content p {
  margin: 1rem 0 0;
  color: rgba(255, 255, 255, 0.78);
  font-size: 0.98rem;
  line-height: 1.7;
}

.solar-impact__content a {
  width: fit-content;
  min-height: 44px;
  margin-top: 1.4rem;
  padding: 0 1rem;
  display: inline-flex;
  align-items: center;
  gap: 0.55rem;
  border: 1px solid #10e66d;
  border-radius: 8px;
  color: #ffffff;
  font-size: 0.84rem;
  font-weight: 950;
}

.solar-impact__cards {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 1rem;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .solar-impact__grid {
    grid-template-columns: 1fr;
  }

  .solar-impact__content {
    max-width: 620px;
  }

  .solar-impact__cards {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 639px) {
  .solar-impact {
    padding: 3.5rem 0 15rem;
    border-radius: 0 0 24px 24px;
  }

  .solar-impact__earth {
    right: -140px;
    bottom: -230px;
    width: 430px;
    height: 430px;
  }

  .solar-impact__grid {
    grid-template-columns: 1fr;
    gap: 1.8rem;
  }

  .solar-impact__cards {
    grid-template-columns: 1fr;
  }

  .solar-impact__content a {
    width: 100%;
    justify-content: center;
  }
}
</style>