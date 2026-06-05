import js from "@eslint/js"
import globals from "globals"
import pluginVue from "eslint-plugin-vue"

export default [
  js.configs.recommended,
  ...pluginVue.configs["flat/recommended"],
  {
    files: ["**/*.{js,vue}"],
    languageOptions: {
      ecmaVersion: "latest",
      sourceType: "module",
      globals: {
        ...globals.browser,
        ...globals.node
      }
    },
    rules: {
      "vue/multi-word-component-names": "off",
      "vue/no-v-html": "off",
      "no-console": ["warn", { "allow": ["warn", "error"] }]
    }
  }
]
