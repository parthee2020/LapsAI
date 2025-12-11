/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./**/*.html",
    "./**/*.razor",
    "../LapsAI/**/*.razor",
    "../LapsAI.Shared/**/*.razor",
    "../LapsAI.Web/**/*.razor",
    "../LapsAI.Web/**/*.cshtml",
    "../LapsAI.Web/**/*.html"
  ],
  safelist: [
    // Add patterns or explicit class names that are created dynamically at runtime
    { pattern: /^bg-(red|green|blue)-(100|200|300|400|500)$/ },
    'text-center',
    'hidden'
  ],
  theme: {
    extend: {},
  },
  plugins: [],
}

