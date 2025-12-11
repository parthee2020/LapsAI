/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./wwwroot/index.html",
    "./**/*.razor",
    "./**/*.html",
    "./**/*.cshtml"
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

