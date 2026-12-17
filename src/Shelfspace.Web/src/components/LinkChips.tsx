import { Button, Group, Tooltip } from '@mantine/core';
import type { ProfileLink } from '../api/types';
import { platforms } from '../platforms';

/** A profile's links as small buttons. Discord has no profile pages, so it shows the handle without a link. */
export function LinkChips({ links }: { links: ProfileLink[] }) {
	if (links.length === 0) {
		return null;
	}
	return (
		<Group gap="xs">
			{links.map((link) => {
				const info = platforms[link.platform];
				const Icon = info.icon;
				const text = link.platform === 'Website' ? link.handle.replace(/^https?:\/\//, '').replace(/\/$/, '') : link.handle;
				const icon = <Icon size={16} />;
				if (!link.url) {
					return (
						<Tooltip key={link.platform} label={`${info.label}: ${link.handle}`}>
							<Button size="compact-sm" variant="default" leftSection={icon} component="span">
								{text}
							</Button>
						</Tooltip>
					);
				}
				return (
					<Button
						key={link.platform}
						size="compact-sm"
						variant="default"
						leftSection={icon}
						component="a"
						href={link.url}
						target="_blank"
						rel="noopener noreferrer me"
						title={`${info.label}: ${link.handle}`}
					>
						{text}
					</Button>
				);
			})}
		</Group>
	);
}
