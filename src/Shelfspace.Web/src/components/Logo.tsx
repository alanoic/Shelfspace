import { Group, Text, ThemeIcon, UnstyledButton } from '@mantine/core';
import { IconBooks } from '@tabler/icons-react';
import { Link } from 'react-router';

/** The wordmark; links home. */
export function Logo({ size = 'md' }: { size?: 'md' | 'xl' }) {
	const large = size === 'xl';
	return (
		<UnstyledButton component={Link} to="/" aria-label="Shelfspace home">
			<Group gap={large ? 'sm' : 6} wrap="nowrap">
				<ThemeIcon size={large ? 56 : 32} radius={large ? 'lg' : 'md'} variant="filled">
					<IconBooks size={large ? 32 : 20} stroke={1.8} />
				</ThemeIcon>
				<Text ff="heading" fw={800} fz={large ? 40 : 'lg'} lh={1}>
					Shelfspace
				</Text>
			</Group>
		</UnstyledButton>
	);
}
