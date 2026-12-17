export default {
  content: ['./index.html', './src/**/*.{vue,ts}'],
  theme: {
    extend: {
      colors: {
        primary: '#2D5016', accent: '#C65D3A', secondary: '#1E3A8A',
        bg: '#F8F7F4', surface: '#FFFFFF', text: '#1F2937', muted: '#6B7280',
        pine: '#1D5C3F', headerbg: '#EEF1EA', footerbg: '#14382B', footertext: '#C9D6CC',
        hero: '#0F2B21', band: '#E8EFE7', sand: '#EDE8DE', mist: '#E9F1F5',
        pineDeep: '#123B2C', pineBright: '#2E7D5B'
      },
      fontFamily: { sans: ['Inter','system-ui','Segoe UI','sans-serif'] },
      maxWidth: { '6xl': '72rem' },
      borderRadius: { card: '12px', control: '8px' }
    }
  },
  plugins: []
}