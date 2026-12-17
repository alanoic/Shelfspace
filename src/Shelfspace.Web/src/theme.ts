import { createTheme, type MantineColor } from '@mantine/core';

/**
 * The app's look in one place. The frame stays neutral (Mantine's grays); each media type gets its own colour.
 */
export const theme = createTheme({
	primaryColor: 'cyan',
	primaryShade: { light: 7, dark: 5 },
	defaultRadius: 'md',
	fontFamily: '"Inter Variable", system-ui, -apple-system, "Segoe UI", Roboto, sans-serif',
	headings: {
		fontFamily: '"Manrope Variable", "Inter Variable", system-ui, sans-serif',
		fontWeight: '800',
	},
	cursorType: 'pointer',
	components: {
		Card: { defaultProps: { withBorder: true, shadow: 'none' } },
		Paper: { defaultProps: { withBorder: true } },
	},
});

/** The colour of each media type, used for its tab, badges and placeholder covers. */
export const mediaColors = {
	books: 'orange',
	videos: 'grape',
} as const satisfies Record<string, MantineColor>;
