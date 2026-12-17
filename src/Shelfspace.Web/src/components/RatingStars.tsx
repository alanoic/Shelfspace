import { Group, Rating, Text, type MantineSize } from '@mantine/core';

/** The API rates 1 to 10; shown as five stars with halves (7 = three and a half stars). */
export function RatingStars({ value, size = 'sm', showNumber = false }: { value: number; size?: MantineSize; showNumber?: boolean }) {
	return (
		<Group gap={6} wrap="nowrap">
			<Rating value={value / 2} fractions={2} readOnly size={size} aria-label={`Rated ${value} out of 10`} />
			{showNumber && (
				<Text fz="sm" c="dimmed">
					{value}/10
				</Text>
			)}
		</Group>
	);
}

/** Picks a rating of 1 to 10 as half stars; clicking the current value again clears it. */
export function RatingInput({ value, onChange, label }: { value: number | null; onChange: (value: number | null) => void; label?: string }) {
	return (
		<div>
			{label && (
				<Text fz="sm" fw={500} mb={4}>
					{label}
				</Text>
			)}
			<Group gap="sm">
				<Rating
					value={(value ?? 0) / 2}
					fractions={2}
					onChange={(stars) => {
						const next = Math.round(stars * 2);
						onChange(next === value || next < 1 ? null : next);
					}}
					aria-label={label ?? 'Rating'}
				/>
				<Text fz="sm" c="dimmed">
					{value ? `${value}/10` : 'Not rated'}
				</Text>
			</Group>
		</div>
	);
}
