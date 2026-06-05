<template>
  <section class="home-process">
    <div class="container">
      <HomeSectionHeader eyebrow="Nuestro proceso">
        Así trabajamos contigo
      </HomeSectionHeader>

      <div class="home-process__timeline">
        <article
          v-for="(step, index) in processSteps"
          :key="step.title"
          class="home-process__step"
        >
          <span class="home-process__number">
            {{ index + 1 }}
          </span>

          <div>
            <h3>{{ step.title }}</h3>
            <p>{{ step.text }}</p>
          </div>
        </article>
      </div>
    </div>
  </section>
</template>

<script setup>
import HomeSectionHeader from "@/modules/home/components/HomeSectionHeader.vue"
import { processSteps } from "@/modules/home/data/home.static"
</script>

<style scoped>
.home-process {
  padding: 2.5rem 0 4.2rem;
  background: #ffffff;
}

.home-process__timeline {
  position: relative;
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 1.3rem;
}

.home-process__timeline::before {
  content: "";
  position: absolute;
  top: 29px;
  left: 8%;
  right: 8%;
  height: 2px;
  background: linear-gradient(90deg, transparent, rgba(29, 102, 255, 0.35), transparent);
}

.home-process__step {
  position: relative;
  z-index: 2;
  display: grid;
  justify-items: center;
  text-align: center;
}

.home-process__number {
  width: 56px;
  height: 56px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 7px solid #ffffff;
  border-radius: 50%;
  background: #1d66ff;
  color: #ffffff;
  font-size: 1.05rem;
  font-weight: 950;
  box-shadow: 0 12px 28px rgba(29, 102, 255, 0.22);
}

.home-process__step h3 {
  margin: 0.8rem 0 0;
  color: #071a3d;
  font-size: 1rem;
}

.home-process__step p {
  max-width: 230px;
  margin: 0.35rem auto 0;
  color: #52637a;
  font-size: 0.83rem;
  line-height: 1.45;
}

@media (min-width: 640px) and (max-width: 1023px) {
  .home-process__timeline {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .home-process__timeline::before {
    display: none;
  }

  .home-process__step {
    padding: 1.2rem;
    border: 1px solid rgba(226, 233, 244, 0.95);
    border-radius: 18px;
    background: #ffffff;
    box-shadow: 0 16px 36px rgba(15, 23, 42, 0.05);
  }
}

@media (max-width: 639px) {
  .home-process {
    padding: 2.5rem 0 3.4rem;
  }

  .home-process__timeline {
    max-width: 340px;
    margin-inline: auto;
    grid-template-columns: 1fr;
    gap: 0;
  }

  .home-process__timeline::before {
    top: 0;
    bottom: 0;
    left: 28px;
    right: auto;
    width: 2px;
    height: auto;
    background: rgba(29, 102, 255, 0.2);
  }

  .home-process__step {
    grid-template-columns: auto 1fr;
    justify-items: start;
    gap: 1rem;
    padding-bottom: 1.25rem;
    text-align: left;
  }

  .home-process__number {
    width: 56px;
    height: 56px;
  }

  .home-process__step h3 {
    margin-top: 0.25rem;
  }

  .home-process__step p {
    max-width: none;
    margin-inline: 0;
  }
}
</style>