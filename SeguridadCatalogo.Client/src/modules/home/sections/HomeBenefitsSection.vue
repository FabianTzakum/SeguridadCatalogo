<template>
  <section id="nosotros" ref="scope" class="home-benefits">
    <div class="container">
      <div data-home-reveal>
        <HomeSectionHeader>
        </HomeSectionHeader>
      </div>

      <div class="home-benefits__grid">
        <article
          v-for="item in benefits"
          :key="item.title"
          class="home-benefits__item"
          data-home-reveal
        >
          <span class="home-benefits__icon">
            <UiIcon :name="item.icon" :size="40" />
          </span>

          <div>
            <h3>{{ item.title }}</h3>
            <p>{{ item.text }}</p>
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
import { benefits } from "@/modules/home/data/home.static"

const { scope } = useHomeReveal({
  stagger: 80,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.home-benefits {
  padding: 2.6rem 0 4rem;
  background: var(--color-body);
}

.home-benefits [data-home-reveal] {
  opacity: 0;
  transform: translateY(16px);
  transition:
    opacity 560ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 560ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-benefits [data-home-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.home-benefits__grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 1.4rem;
}

.home-benefits__item {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.9rem;
  align-items: center;
  transition:
    transform var(--transition-base),
    opacity var(--transition-base);
}

.home-benefits__item:hover {
  transform: translateY(-3px);
}

.home-benefits__icon {
  color: var(--color-primary);
  transition:
    transform var(--transition-base),
    color var(--transition-base),
    filter var(--transition-base);
}

.home-benefits__item:hover .home-benefits__icon {
  transform: scale(1.08) rotate(-2deg);
  filter: drop-shadow(0 10px 16px rgba(29, 102, 255, 0.18));
}

.home-benefits__item:nth-child(1) .home-benefits__icon,
.home-benefits__item:nth-child(4) .home-benefits__icon {
  color: var(--color-secondary);
}

.home-benefits__item:nth-child(3) .home-benefits__icon {
  color: var(--color-tech);
}

.home-benefits__item h3 {
  margin: 0;
  color: var(--color-dark);
  font-size: 0.96rem;
  line-height: 1.2;
}

.home-benefits__item p {
  margin: 0.32rem 0 0;
  color: var(--color-text-muted);
  font-size: 0.83rem;
  line-height: 1.45;
}

@media (min-width: 640px) and (max-width: 1023px) {
  .home-benefits__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 1.6rem;
  }

  .home-benefits__item {
    padding: 1.1rem;
    border: 1px solid var(--color-border-soft);
    border-radius: 18px;
    background: var(--color-card);
    box-shadow: var(--shadow-xs);
  }
}

@media (max-width: 639px) {
  .home-benefits {
    padding: 2.8rem 0 3.4rem;
  }

  .home-benefits__grid {
    grid-template-columns: 1fr;
    gap: 1.5rem;
  }

  .home-benefits__item {
    align-items: start;
  }

  .home-benefits__item:hover,
  .home-benefits__item:hover .home-benefits__icon {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .home-benefits [data-home-reveal],
  .home-benefits__item,
  .home-benefits__icon {
    opacity: 1;
    transform: none;
    transition: none;
    filter: none;
  }

  .home-benefits__item:hover,
  .home-benefits__item:hover .home-benefits__icon {
    transform: none;
  }
}
</style>