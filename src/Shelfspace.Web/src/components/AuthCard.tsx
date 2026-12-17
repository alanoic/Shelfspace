import { Container, Paper, Stack, Text, Title } from '@mantine/core';
import type { ReactNode } from 'react';

/** The narrow centred card the sign-in, register and username pages share. */
export function AuthCard({ title, description, step, children }: { title: string; description?: ReactNode; step?: string; children: ReactNode }) {
	return (
		<Container size={440} py={64}>
			<Paper p="xl" radius="lg">
				<Stack gap="lg">
					<div>
						{step && (
							<Text fz="xs" fw={700} tt="uppercase" c="dimmed" mb={4}>
								{step}
							</Text>
						)}
						<Title order={2}>{title}</Title>
						{description && (
							<Text c="dimmed" fz="sm" mt={6}>
								{description}
							</Text>
						)}
					</div>
					{children}
				</Stack>
			</Paper>
		</Container>
	);
}
