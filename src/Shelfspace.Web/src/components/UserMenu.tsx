import { Button, Group, Menu, UnstyledButton } from '@mantine/core';
import { IconBooks, IconLogout, IconSettings, IconUserEdit } from '@tabler/icons-react';
import { Link, useNavigate } from 'react-router';
import { useLogout, useSession } from '../api/queries';
import { UserAvatar } from './UserAvatar';

/** Sign-in buttons for visitors, the avatar menu for signed-in users. */
export function UserMenu() {
	const { data: session } = useSession();
	const logout = useLogout();
	const navigate = useNavigate();

	if (!session || session.state === 'signedOut') {
		return (
			<Group gap="xs" wrap="nowrap">
				<Button component={Link} to="/login" variant="default">
					Sign in
				</Button>
				<Button component={Link} to="/register" visibleFrom="xs">
					Create account
				</Button>
			</Group>
		);
	}

	const signOut = () => logout.mutate(undefined, { onSuccess: () => navigate('/') });
	const profile = session.state === 'ready' ? session.profile : null;

	return (
		<Menu position="bottom-end" width={200}>
			<Menu.Target>
				<UnstyledButton aria-label="Account menu">
					<UserAvatar username={profile?.username ?? '?'} displayName={profile?.displayName} avatarUrl={profile?.avatarUrl} />
				</UnstyledButton>
			</Menu.Target>
			<Menu.Dropdown>
				{profile && (
					<>
						<Menu.Label>@{profile.username}</Menu.Label>
						<Menu.Item component={Link} to={`/u/${encodeURIComponent(profile.username)}`} leftSection={<IconBooks size={16} />}>
							My shelf
						</Menu.Item>
						<Menu.Item component={Link} to="/settings/profile" leftSection={<IconUserEdit size={16} />}>
							Edit profile
						</Menu.Item>
						<Menu.Item component={Link} to="/settings/account" leftSection={<IconSettings size={16} />}>
							Account
						</Menu.Item>
						<Menu.Divider />
					</>
				)}
				<Menu.Item leftSection={<IconLogout size={16} />} onClick={signOut}>
					Sign out
				</Menu.Item>
			</Menu.Dropdown>
		</Menu>
	);
}
