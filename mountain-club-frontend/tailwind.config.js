export default {
  content: ['./index.html', './src/**/*.{vue,js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        primary: '#2D5016',
        accent: '#C65D3A',
        secondary: '#1E3A8A',
        bg: '#F8F7F4',
        surface: '#FFFFFF',
        text: '#1F2937',
        muted: '#6B7280',
      },
      fontFamily: { sans: ['Inter', 'system-ui', 'sans-serif'] },
      maxWidth: { '6xl': '72rem' },
      borderRadius: { card: '12px', control: '8px' }
    },
  },
  plugins: [],
}