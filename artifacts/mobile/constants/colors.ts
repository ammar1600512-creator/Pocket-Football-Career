/**
 * Semantic design tokens for the mobile app.
 *
 * These tokens mirror the naming conventions used in web artifacts (index.css)
 * so that multi-artifact projects share a cohesive visual identity.
 *
 * Replace the placeholder values below with values that match the project's
 * brand. If a sibling web artifact exists, read its index.css and convert the
 * HSL values to hex so both artifacts use the same palette.
 *
 * To add dark mode, add a `dark` key with the same token names.
 * The useColors() hook will automatically pick it up.
 */

const colors = {
  light: {
    text: '#F4F8EC',
    tint: '#C7F36B',
    background: '#071411',
    foreground: '#F4F8EC',
    card: '#12221C',
    cardForeground: '#F4F8EC',
    primary: '#C7F36B',
    primaryForeground: '#15220C',
    secondary: '#20352A',
    secondaryForeground: '#E4EEDC',
    muted: '#1B2C23',
    mutedForeground: '#9AAE9D',
    accent: '#426B48',
    accentForeground: '#F4F8EC',
    destructive: '#F06D62',
    destructiveForeground: '#FFFFFF',
    border: '#314638',
    input: '#314638',
  },
  dark: {
    text: '#F4F8EC',
    tint: '#C7F36B',
    background: '#071411',
    foreground: '#F4F8EC',
    card: '#12221C',
    cardForeground: '#F4F8EC',
    primary: '#C7F36B',
    primaryForeground: '#15220C',
    secondary: '#20352A',
    secondaryForeground: '#E4EEDC',
    muted: '#1B2C23',
    mutedForeground: '#9AAE9D',
    accent: '#426B48',
    accentForeground: '#F4F8EC',
    destructive: '#F06D62',
    destructiveForeground: '#FFFFFF',
    border: '#314638',
    input: '#314638',
  },

  radius: 12,
};

export default colors;
