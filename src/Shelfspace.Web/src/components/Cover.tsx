import { Box, Image, Text } from '@mantine/core';
import { useState } from 'react';

interface CoverProps {
	src: string | null;
	title: string;
	color: string;
	className?: string;
}

/** A cover or poster at 2:3. Without an image (or when it fails to load), a placeholder in the media colour with the title. */
export function Cover({ src, title, color, className }: CoverProps) {
	const [failed, setFailed] = useState(false);
	if (src && !failed) {
		return <Image src={src} alt="" className={className} fit="cover" w="100%" h="100%" loading="lazy" onError={() => setFailed(true)} />;
	}
	return (
		<Box
			className={className}
			p="xs"
			w="100%"
			h="100%"
			style={{
				display: 'flex',
				alignItems: 'flex-end',
				background: `linear-gradient(160deg, var(--mantine-color-${color}-4), var(--mantine-color-${color}-8))`,
			}}
		>
			<Text c="white" fw={700} fz="sm" lh={1.2} lineClamp={4} ff="heading">
				{title}
			</Text>
		</Box>
	);
}
