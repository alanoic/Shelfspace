import { Avatar, type AvatarProps } from '@mantine/core';

interface UserAvatarProps extends Omit<AvatarProps, 'src' | 'name'> {
	username: string;
	displayName?: string | null;
	avatarUrl?: string | null;
}

/** A profile picture, or the initials of the name in a colour picked from the username. */
export function UserAvatar({ username, displayName, avatarUrl, ...props }: UserAvatarProps) {
	return <Avatar src={avatarUrl ?? undefined} name={displayName || username} color="initials" alt="" {...props} />;
}
