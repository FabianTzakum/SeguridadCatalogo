import { createApp } from "vue"
import { createPinia } from "pinia"

import "@/shims/ziggyRoute"

import App from "@/App.vue"
import router from "@/router"

import "@/assets/css/app.css"

const app = createApp(App)

app.use(createPinia())
app.use(router)

app.mount("#app")
