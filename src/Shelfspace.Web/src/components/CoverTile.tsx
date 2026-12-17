import { Box, Group, Text, UnstyledButton } from '@mantine/core';
import type { ReactNode } from 'react';
import { Cover } from './Cover';
import classes from './CoverTile.module.css';

interface CoverTileProps {
	title: string;
	subtitle?: string;
	cover: string | null;
	color: string;
	/** Shown before the subtitle, such as a status dot. */
	marker?: ReactNode;
	onClick: () => void;
}

/** A shelf item: cover, title and subtitle, opening the item when clicked. */
export function CoverTile({ title, subtitle, cover, color, marker, onClick }: CoverTileProps) {
	return (
		<UnstyledButton className={classes.tile} onClick={onClick} aria-label={subtitle ? `${title}, ${subtitle}` : title}>
			<Cover src={cover} title={title} color={color} className={classes.cover} />
			<Text fz="sm" fw={600} mt="xs" truncate="end">
				{title}
			</Text>
			<Group gap={6} wrap="nowrap">
				{marker}
				<Text fz="xs" c="dimmed" truncate="end">
					{subtitle}
				</Text>
			</Group>
		</UnstyledButton>
	);
}

/** The owner's dashed "Add" tile at the start of a shelf. */
export function AddTile({ label, color, icon, onClick }: { label: string; color: string; icon: ReactNode; onClick: () => void }) {
	return (
		<UnstyledButton className={classes.tile} onClick={onClick}>
			<Box
				className={classes.cover}
				style={{
					border: `2px dashed var(--mantine-color-${color}-light-color)`,
					boxShadow: 'none',
					display: 'flex',
					flexDirection: 'column',
					alignItems: 'center',
					justifyContent: 'center',
					gap: 8,
					color: `var(--mantine-color-${color}-light-color)`,
					background: `var(--mantine-color-${color}-light)`,
				}}
			>
				{icon}
				<Text fz="sm" fw={600}>
					{label}
				</Text>
			</Box>
		</UnstyledButton>
	);
}
