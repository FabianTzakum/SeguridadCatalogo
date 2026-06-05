<template>
  <Teleport to="body">
    <transition name="quote-cart-fade">
      <button
        v-if="cartState.isOpen"
        class="quote-cart__overlay"
        type="button"
        aria-label="Cerrar carrito de cotización"
        @click="closeCart"
      ></button>
    </transition>

    <transition name="quote-cart-slide">
      <aside
        v-if="cartState.isOpen"
        class="quote-cart"
        aria-label="Carrito de cotización"
      >
        <header class="quote-cart__header">
          <div>
            <span>Carrito de cotización</span>
            <strong>{{ count }} {{ count === 1 ? "producto" : "productos" }}</strong>
          </div>

          <button
            type="button"
            aria-label="Cerrar carrito"
            @click="closeCart"
          >
            <UiIcon name="x" :size="22" />
          </button>
        </header>

        <section
          v-if="!hasItems"
          class="quote-cart__empty"
        >
          <UiIcon name="cart" :size="38" />

          <strong>Tu carrito está vacío</strong>

          <p>Agrega productos desde el catálogo para crear una cotización.</p>
        </section>

        <template v-else>
          <section class="quote-cart__list">
            <article
              v-for="item in items"
              :key="item.id || item.slug"
              class="quote-cart__item"
              :class="{ 'quote-cart__item--backorder': item.isBackorder }"
            >
              <img
                v-if="item.image"
                :src="item.image"
                :alt="item.name"
                loading="lazy"
              />

              <span
                v-else
                class="quote-cart__item-empty"
              >
                <UiIcon name="package" :size="24" />
              </span>

              <div class="quote-cart__item-body">
                <strong>{{ item.name }}</strong>

                <small>{{ item.brand || item.model || item.sku || "Producto" }}</small>

                <span class="quote-cart__price">
                  {{ item.formattedPrice }}
                </span>

                <span
                  class="quote-cart__stock"
                  :class="{ 'quote-cart__stock--backorder': item.isBackorder }"
                >
                  {{ item.stockLabel || "No controlado" }}
                </span>

                <div class="quote-cart__qty">
                  <button
                    type="button"
                    @click="decrementItem(item.id || item.slug)"
                  >
                    −
                  </button>

                  <b>{{ item.quantity }}</b>

                  <button
                    type="button"
                    @click="incrementItem(item.id || item.slug)"
                  >
                    +
                  </button>
                </div>
              </div>

              <button
                class="quote-cart__remove"
                type="button"
                aria-label="Quitar producto"
                @click="removeItem(item.id || item.slug)"
              >
                <UiIcon name="trash" :size="18" />
              </button>
            </article>
          </section>

          <footer class="quote-cart__footer">
            <div class="quote-cart__total">
              <span>Total estimado</span>
              <strong>{{ formattedSubtotal }}</strong>
            </div>

            <button
              class="quote-cart__finalize"
              type="button"
              :disabled="!items.length"
              @click="finalizeQuote"
            >
              <UiIcon name="file" :size="18" />
              Finalizar cotización
            </button>

            <button
              class="quote-cart__clear"
              type="button"
              @click="clearCart"
            >
              Vaciar carrito
            </button>
          </footer>
        </template>
      </aside>
    </transition>
  </Teleport>
</template>

<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"
import { useQuoteCart } from "@/modules/quote/composables/useQuoteCart"

const {
  cartState,
  items,
  count,
  formattedSubtotal,
  hasItems,
  incrementItem,
  decrementItem,
  removeItem,
  clearCart,
  closeCart,
  finalizeQuote
} = useQuoteCart()
</script>

<style scoped>
.quote-cart__overlay {
  position: fixed;
  inset: 0;
  z-index: 180;
  border: 0;
  background: rgba(7, 18, 42, 0.46);
  backdrop-filter: blur(6px);
}

.quote-cart {
  position: fixed;
  top: 0;
  right: 0;
  z-index: 190;
  width: min(100%, 430px);
  height: 100dvh;
  display: grid;
  grid-template-rows: auto 1fr auto;
  overflow: hidden;
  border-left: 1px solid var(--color-border-soft);
  background: #ffffff;
  color: var(--color-dark);
  box-shadow: -24px 0 60px rgba(7, 18, 42, 0.18);
}

.quote-cart__header {
  min-height: 88px;
  padding: 1.25rem;
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  align-items: center;
  border-bottom: 1px solid var(--color-border-soft);
}

.quote-cart__header span {
  display: block;
  color: var(--color-text-muted);
  font-size: 0.78rem;
  font-weight: 900;
  text-transform: uppercase;
  letter-spacing: 0.08em;
}

.quote-cart__header strong {
  display: block;
  margin-top: 0.2rem;
  font-size: 1.55rem;
  line-height: 1;
  letter-spacing: -0.055em;
}

.quote-cart__header button,
.quote-cart__remove,
.quote-cart__qty button {
  border: 0;
  cursor: pointer;
}

.quote-cart__header button {
  width: 42px;
  height: 42px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 14px;
  background: var(--color-surface);
  color: var(--color-dark);
}

.quote-cart__empty {
  padding: 2rem;
  display: grid;
  place-items: center;
  align-content: center;
  gap: 0.6rem;
  text-align: center;
  color: var(--color-text-muted);
}

.quote-cart__empty svg {
  color: var(--color-primary);
}

.quote-cart__empty strong {
  color: var(--color-dark);
  font-size: 1.2rem;
}

.quote-cart__empty p {
  max-width: 280px;
  margin: 0;
  line-height: 1.55;
}

.quote-cart__list {
  min-height: 0;
  overflow-y: auto;
  padding: 0.4rem 1.25rem 1.25rem;
}

.quote-cart__item {
  position: relative;
  padding: 1rem 2.3rem 1rem 0;
  display: grid;
  grid-template-columns: 86px minmax(0, 1fr);
  gap: 0.9rem;
  border-bottom: 1px solid var(--color-border-soft);
}

.quote-cart__item--backorder {
  background:
    linear-gradient(90deg, rgba(255, 138, 0, 0.08), transparent 56%);
}

.quote-cart__item img,
.quote-cart__item-empty {
  width: 86px;
  height: 76px;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: var(--color-surface);
}

.quote-cart__item img {
  object-fit: contain;
  padding: 0.45rem;
}

.quote-cart__item-empty {
  display: grid;
  place-items: center;
  color: var(--color-primary);
}

.quote-cart__item-body {
  min-width: 0;
  display: grid;
  align-content: start;
  gap: 0.25rem;
}

.quote-cart__item-body strong {
  min-width: 0;
  color: var(--color-dark);
  font-size: 0.94rem;
  line-height: 1.22;
}

.quote-cart__item-body small {
  color: var(--color-text-muted);
  font-size: 0.78rem;
}

.quote-cart__price {
  color: var(--color-primary);
  font-size: 0.92rem;
  font-weight: 950;
}

.quote-cart__stock {
  width: fit-content;
  min-height: 25px;
  padding: 0 0.55rem;
  display: inline-flex;
  align-items: center;
  border-radius: 999px;
  background: #e7f8ef;
  color: #15803d;
  font-size: 0.72rem;
  font-weight: 950;
}

.quote-cart__stock--backorder {
  background: #fff4e4;
  color: #b45309;
}

.quote-cart__qty {
  width: fit-content;
  min-height: 34px;
  margin-top: 0.25rem;
  display: inline-grid;
  grid-template-columns: 34px 38px 34px;
  align-items: center;
  overflow: hidden;
  border: 1px solid var(--color-border-soft);
  border-radius: 11px;
}

.quote-cart__qty button {
  height: 34px;
  background: var(--color-surface);
  color: var(--color-primary);
  font-size: 1.1rem;
  font-weight: 950;
}

.quote-cart__qty b {
  text-align: center;
  font-size: 0.9rem;
}

.quote-cart__remove {
  position: absolute;
  top: 1rem;
  right: 0;
  width: 32px;
  height: 32px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 10px;
  background: transparent;
  color: var(--color-text-muted);
}

.quote-cart__footer {
  padding: 1.25rem;
  display: grid;
  gap: 0.9rem;
  border-top: 1px solid var(--color-border-soft);
  background: linear-gradient(180deg, #ffffff, var(--color-surface));
}

.quote-cart__total {
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  align-items: end;
}

.quote-cart__total span {
  color: var(--color-text-muted);
  font-size: 0.9rem;
  font-weight: 850;
}

.quote-cart__total strong {
  color: var(--color-dark);
  font-size: 1.3rem;
  letter-spacing: -0.04em;
}

.quote-cart__finalize,
.quote-cart__clear {
  min-height: 50px;
  border: 0;
  border-radius: 14px;
  cursor: pointer;
  font-weight: 950;
}

.quote-cart__finalize {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.55rem;
  background: var(--color-primary);
  color: #ffffff;
  box-shadow: var(--shadow-blue);
}

.quote-cart__clear {
  background: transparent;
  color: var(--color-text-muted);
}

.quote-cart-fade-enter-active,
.quote-cart-fade-leave-active,
.quote-cart-slide-enter-active,
.quote-cart-slide-leave-active {
  transition: 220ms ease;
}

.quote-cart-fade-enter-from,
.quote-cart-fade-leave-to {
  opacity: 0;
}

.quote-cart-slide-enter-from,
.quote-cart-slide-leave-to {
  transform: translateX(100%);
}

@media (max-width: 640px) {
  .quote-cart {
    width: min(100%, 410px);
    border-left: 0;
    border-radius: 24px 0 0 24px;
  }
}
</style>
