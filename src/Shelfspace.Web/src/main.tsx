import '@fontsource-variable/inter';
import '@fontsource-variable/manrope';
import '@mantine/core/styles.css';
import '@mantine/dropzone/styles.css';
import '@mantine/notifications/styles.css';

import { ColorSchemeScript, MantineProvider } from '@mantine/core';
import { ModalsProvider } from '@mantine/modals';
import { Notifications } from '@mantine/notifications';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { RouterProvider } from 'react-router';
import { ApiError } from './api/client';
import { router } from './app/router';
import { theme } from './theme';

const queryClient = new QueryClient({
	defaultOptions: {
		queries: {
			staleTime: 30_000,
			// Retrying a 4xx (not found, signed out) only delays the answer.
			retry: (failureCount, error) => !(error instanceof ApiError && error.status < 500) && failureCount < 2,
		},
	},
});

createRoot(document.getElementById('root')!).render(
	<StrictMode>
		<ColorSchemeScript defaultColorScheme="auto" />
		<MantineProvider theme={theme} defaultColorScheme="auto">
			<QueryClientProvider client={queryClient}>
				<ModalsProvider>
					<Notifications position="bottom-right" />
					<RouterProvider router={router} />
				</ModalsProvider>
			</QueryClientProvider>
		</MantineProvider>
	</StrictMode>,
);
