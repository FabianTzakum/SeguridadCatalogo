<template>
  <section id="soluciones" ref="scope" class="home-solutions">
    <div class="container">
      <div data-home-reveal>
        <HomeSectionHeader
          text="Explora soluciones en videovigilancia, redes, alarmas y control vehicular para hogares, negocios y proyectos profesionales."
        >
          Encuentra lo que necesitas
        </HomeSectionHeader>
      </div>

      <div class="home-solutions__grid">
        <article
          v-for="item in solutions"
          :key="item.id"
          class="home-solutions__card"
          data-home-reveal
        >
          <a
            class="home-solutions__media"
            :href="item.href"
            :aria-label="`Ver categoría ${item.title}`"
          >
            <img :src="item.image" :alt="item.title" loading="lazy" />

            <span class="home-solutions__icon">
              <UiIcon :name="item.icon" :size="27" />
            </span>

            <!-- <span class="home-solutions__tag">
              Catálogo
            </span> -->
          </a>

          <div class="home-solutions__body">
            <div class="home-solutions__heading">
              <span class="home-solutions__eyebrow">
                {{ item.eyebrow }}
              </span>

              <h3>{{ item.title }}</h3>
            </div>

            <p>{{ item.text }}</p>

            <ul>
              <li
                v-for="bullet in item.bullets"
                :key="bullet"
              >
                {{ bullet }}
              </li>
            </ul>

            <a class="home-solutions__link" :href="item.href">
              <span class="home-solutions__link-content">
                <span class="home-solutions__link-label">
                  {{ item.label }}
                </span>

                <span class="home-solutions__link-caption">
                  Explorar productos
                </span>
              </span>

              <span class="home-solutions__link-icon" aria-hidden="true">
                <UiIcon name="arrowRight" :size="17" />
              </span>
            </a>
          </div>
        </article>
      </div>
    </div>
  </section>
</template>

<script setup>
import { useHomeReveal } from "@/modules/home/composables/useHomeReveal"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import HomeSectionHeader from "@/modules/home/components/HomeSectionHeader.vue"
import { solutions } from "@/modules/home/data/home.static"

const { scope } = useHomeReveal({
  stagger: 90,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.home-solutions {
  position: relative;
  overflow: hidden;
  padding: 4.2rem 0 3.5rem;
}

.home-solutions::before {
  content: "";
  position: absolute;
  inset: 0;
  /* background:
    radial-gradient(circle at 8% 10%, rgba(47, 128, 237, 0.08), transparent 30%),
    radial-gradient(circle at 92% 18%, rgba(3, 17, 31, 0.055), transparent 28%); */
  pointer-events: none;
}

.home-solutions > .container {
  position: relative;
  z-index: 1;
}

.home-solutions [data-home-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-solutions [data-home-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.home-solutions__grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 1rem;
}

.home-solutions__card {
  position: relative;
  overflow: hidden;
  display: grid;
  border: 1px solid var(--color-border-soft);
  border-radius: var(--radius-lg);
  background:
    linear-gradient(180deg, rgba(255, 255, 255, 0.98), rgba(248, 251, 255, 0.96));
  box-shadow: var(--shadow-xs);
  transition:
    transform var(--transition-base),
    box-shadow var(--transition-base),
    border-color var(--transition-base);
}

.home-solutions__card:hover {
  transform: translateY(-5px);
  border-color: rgba(29, 102, 255, 0.28);
  box-shadow: var(--shadow-md);
}

.home-solutions__media {
  position: relative;
  height: 178px;
  overflow: hidden;
  display: block;
  background: var(--color-surface-soft);
}

.home-solutions__media::before {
  content: "";
  position: absolute;
  inset: 0;
  z-index: 2;
  background:
    linear-gradient(180deg, rgba(6, 19, 39, 0.04), rgba(6, 19, 39, 0.42)),
    radial-gradient(circle at top right, rgba(255, 255, 255, 0.22), transparent 36%);
  pointer-events: none;
}

.home-solutions__media img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transform: scale(1);
  transition:
    transform 760ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    filter 760ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-solutions__card:hover .home-solutions__media img {
  transform: scale(1.06);
  filter: saturate(1.06) contrast(1.04);
}

.home-solutions__icon {
  position: absolute;
  left: 1rem;
  bottom: 1rem;
  z-index: 3;
  width: 52px;
  height: 52px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 18px;
  background: rgba(255, 255, 255, 0.92);
  color: var(--color-primary);
  box-shadow: var(--shadow-sm);
  backdrop-filter: blur(12px);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.home-solutions__card:hover .home-solutions__icon {
  transform: translateY(-3px) scale(1.03);
  background: var(--color-primary);
  color: #ffffff;
}

.home-solutions__tag {
  position: absolute;
  top: 1rem;
  right: 1rem;
  z-index: 3;
  min-height: 30px;
  padding: 0 0.7rem;
  display: inline-flex;
  align-items: center;
  border: 1px solid rgba(255, 255, 255, 0.22);
  border-radius: 999px;
  background: rgba(3, 17, 31, 0.42);
  color: rgba(255, 255, 255, 0.9);
  font-size: 0.72rem;
  font-weight: 900;
  letter-spacing: 0.03em;
  backdrop-filter: blur(12px);
}

.home-solutions__body {
  min-height: 300px;
  padding: 1.15rem;
  display: flex;
  flex-direction: column;
}

.home-solutions__heading {
  display: grid;
  gap: 0.35rem;
}

.home-solutions__eyebrow {
  color: var(--color-primary);
  font-size: 0.72rem;
  font-weight: 950;
  letter-spacing: 0.11em;
  text-transform: uppercase;
}

.home-solutions__body h3 {
  margin: 0;
  color: var(--color-dark);
  font-size: 1.18rem;
  line-height: 1.12;
  letter-spacing: -0.035em;
}

.home-solutions__body p {
  margin: 0.7rem 0 0;
  color: var(--color-text-muted);
  font-size: 0.91rem;
  line-height: 1.58;
}

.home-solutions__body ul {
  display: grid;
  gap: 0.42rem;
  margin: 1rem 0 1.1rem;
  padding: 0;
  list-style: none;
}

.home-solutions__body li {
  position: relative;
  padding-left: 1.05rem;
  color: var(--color-text);
  font-size: 0.84rem;
  line-height: 1.42;
}

.home-solutions__body li::before {
  content: "";
  position: absolute;
  top: 0.52rem;
  left: 0;
  width: 5px;
  height: 5px;
  border-radius: 50%;
  background: var(--color-primary);
  box-shadow: 0 0 0 4px var(--color-primary-soft);
}

.home-solutions__link {
  position: relative;
  isolation: isolate;
  overflow: hidden;
  width: 100%;
  min-height: 58px;
  margin-top: auto;
  padding: 0.68rem 0.7rem 0.68rem 0.95rem;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.85rem;
  border: 1px solid rgba(29, 102, 255, 0.16);
  border-radius: 17px;
  background:
    linear-gradient(180deg, rgba(255, 255, 255, 0.96), rgba(243, 247, 255, 0.92)),
    radial-gradient(circle at 12% 12%, rgba(29, 102, 255, 0.1), transparent 34%);
  color: var(--color-primary);
  box-shadow:
    inset 0 1px 0 rgba(255, 255, 255, 0.9),
    0 12px 28px rgba(6, 19, 39, 0.06);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.home-solutions__link::before {
  content: "";
  position: absolute;
  inset: 0;
  z-index: -1;
  background:
    linear-gradient(135deg, var(--color-primary), var(--color-primary-hover));
  opacity: 0;
  transition: opacity var(--transition-base);
}

.home-solutions__link::after {
  content: "";
  position: absolute;
  top: -40%;
  left: -30%;
  z-index: -1;
  width: 80%;
  height: 180%;
  background: linear-gradient(
    115deg,
    transparent 0%,
    rgba(255, 255, 255, 0.24) 46%,
    transparent 72%
  );
  transform: translateX(-120%) rotate(8deg);
  transition: transform 680ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-solutions__link:hover {
  transform: translateY(-2px);
  border-color: rgba(29, 102, 255, 0.34);
  color: #ffffff;
  box-shadow:
    0 18px 38px rgba(29, 102, 255, 0.22),
    inset 0 1px 0 rgba(255, 255, 255, 0.16);
}

.home-solutions__link:hover::before {
  opacity: 1;
}

.home-solutions__link:hover::after {
  transform: translateX(150%) rotate(8deg);
}

.home-solutions__link-content {
  min-width: 0;
  display: grid;
  gap: 0.12rem;
}

.home-solutions__link-label {
  display: block;
  font-size: 0.88rem;
  font-weight: 950;
  line-height: 1.15;
  letter-spacing: -0.018em;
}

.home-solutions__link-caption {
  display: block;
  color: var(--color-text-muted);
  font-size: 0.72rem;
  font-weight: 800;
  line-height: 1.2;
  transition: color var(--transition-base);
}

.home-solutions__link:hover .home-solutions__link-caption {
  color: rgba(255, 255, 255, 0.72);
}

.home-solutions__link-icon {
  flex: 0 0 auto;
  width: 36px;
  height: 36px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 13px;
  background: rgba(29, 102, 255, 0.1);
  color: var(--color-primary);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.home-solutions__link:hover .home-solutions__link-icon {
  transform: translateX(2px);
  background: rgba(255, 255, 255, 0.16);
  color: #ffffff;
}

@media (min-width: 1024px) and (max-width: 1180px) {
  .home-solutions__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .home-solutions__body {
    min-height: 260px;
  }
}

@media (min-width: 640px) and (max-width: 1023px) {
  .home-solutions__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .home-solutions__body {
    min-height: 280px;
  }
}

@media (max-width: 639px) {
  .home-solutions {
    padding: 3.4rem 0 2.8rem;
  }

  .home-solutions__grid {
    grid-template-columns: 1fr;
  }

  .home-solutions__card {
    border-radius: var(--radius-lg);
  }

  .home-solutions__card:hover {
    transform: none;
    box-shadow: var(--shadow-xs);
  }

  .home-solutions__media {
    height: 170px;
  }

  .home-solutions__body {
    min-height: auto;
  }

  .home-solutions__card:hover .home-solutions__media img,
  .home-solutions__card:hover .home-solutions__icon {
    transform: none;
  }

  .home-solutions__link {
    min-height: 56px;
    margin-top: 1.15rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .home-solutions [data-home-reveal],
  .home-solutions__card,
  .home-solutions__media img,
  .home-solutions__icon,
  .home-solutions__link,
  .home-solutions__link::before,
  .home-solutions__link::after,
  .home-solutions__link-caption,
  .home-solutions__link-icon {
    opacity: 1;
    transform: none;
    transition: none;
  }

  .home-solutions__card:hover,
  .home-solutions__link:hover {
    transform: none;
  }

  .home-solutions__card:hover .home-solutions__media img,
  .home-solutions__card:hover .home-solutions__icon,
  .home-solutions__link:hover .home-solutions__link-icon {
    transform: none;
  }
}
</style>