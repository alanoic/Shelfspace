import { Badge, type BadgeProps } from '@mantine/core';
import type { ProgressStatus } from '../api/types';
import { statusInfo } from '../media';

export function StatusBadge({ status, ...props }: { status: ProgressStatus } & BadgeProps) {
	const info = statusInfo[status];
	return (
		<Badge color={info.color} variant="light" {...props}>
			{info.label}
		</Badge>
	);
}
