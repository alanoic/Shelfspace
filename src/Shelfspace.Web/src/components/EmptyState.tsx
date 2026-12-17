import { Stack, Text, ThemeIcon } from '@mantine/core';
import type { Icon } from '@tabler/icons-react';
import type { ReactNode } from 'react';

/** A quiet message for an empty list or a missing page, with an optional action. */
export function EmptyState({ icon: IconComponent, title, text, color = 'gray', action }: { icon: Icon; title: string; text?: ReactNode; color?: string; action?: ReactNode }) {
	return (
		<Stack align="center" gap="xs" py={48} ta="center">
			<ThemeIcon size={56} radius="xl" variant="light" color={color}>
				<IconComponent size={28} />
			</ThemeIcon>
			<Text fw={600} mt="xs">
				{title}
			</Text>
			{text && (
				<Text c="dimmed" fz="sm" maw={420}>
					{text}
				</Text>
			)}
			{action}
		</Stack>
	);
}
