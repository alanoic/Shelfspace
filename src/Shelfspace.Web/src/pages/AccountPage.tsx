import { Alert, Button, Container, Group, Modal, Paper, PasswordInput, Stack, Text, Title } from '@mantine/core';
import { useDisclosure } from '@mantine/hooks';
import { IconLogout, IconTrash } from '@tabler/icons-react';
import { useState } from 'react';
import { useNavigate } from 'react-router';
import { errorMessage } from '../api/client';
import { useDeleteAccount, useLogout } from '../api/queries';

export function AccountPage() {
	const logout = useLogout();
	const navigate = useNavigate();
	const [confirming, { open, close }] = useDisclosure(false);

	return (
		<Container size="sm" py="xl">
			<Stack gap="xl">
				<Title order={2}>Account</Title>
				<Paper p="lg">
					<Group justify="space-between">
						<div>
							<Text fw={600}>Sign out</Text>
							<Text fz="sm" c="dimmed">
								Sign out of Shelfspace on this browser.
							</Text>
						</div>
						<Button variant="default" leftSection={<IconLogout size={16} />} loading={logout.isPending} onClick={() => logout.mutate(undefined, { onSuccess: () => navigate('/') })}>
							Sign out
						</Button>
					</Group>
				</Paper>
				<Paper p="lg" style={{ borderColor: 'var(--mantine-color-red-outline)' }}>
					<Group justify="space-between">
						<div>
							<Text fw={600}>Delete account</Text>
							<Text fz="sm" c="dimmed">
								Removes your profile, picture and shelves for good.
							</Text>
						</div>
						<Button color="red" variant="light" leftSection={<IconTrash size={16} />} onClick={open}>
							Delete account
						</Button>
					</Group>
				</Paper>
			</Stack>
			<DeleteAccountModal opened={confirming} onClose={close} />
		</Container>
	);
}

function DeleteAccountModal({ opened, onClose }: { opened: boolean; onClose: () => void }) {
	const remove = useDeleteAccount();
	const navigate = useNavigate();
	const [password, setPassword] = useState('');

	return (
		<Modal opened={opened} onClose={onClose} title={<Text fw={700}>Delete your account?</Text>} centered>
			<form
				onSubmit={(event) => {
					event.preventDefault();
					remove.mutate(password, { onSuccess: () => navigate('/', { replace: true }) });
				}}
			>
				<Stack>
					<Text fz="sm">This removes your profile, your picture and everything on your shelves. It can't be undone.</Text>
					{remove.isError && (
						<Alert color="red" variant="light">
							{errorMessage(remove.error)}
						</Alert>
					)}
					<PasswordInput label="Your password" autoComplete="current-password" value={password} onChange={(event) => setPassword(event.currentTarget.value)} data-autofocus />
					<Group justify="flex-end">
						<Button variant="default" onClick={onClose}>
							Cancel
						</Button>
						<Button type="submit" color="red" disabled={!password} loading={remove.isPending}>
							Delete my account
						</Button>
					</Group>
				</Stack>
			</form>
		</Modal>
	);
}
