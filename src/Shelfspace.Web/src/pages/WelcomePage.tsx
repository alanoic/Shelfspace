import { Alert, Button, Stack, TextInput } from '@mantine/core';
import { useForm } from '@mantine/form';
import { useState } from 'react';
import { useNavigate } from 'react-router';
import { ApiError, errorMessage } from '../api/client';
import { useSaveProfile } from '../api/queries';
import { AuthCard } from '../components/AuthCard';
import { UsernameInput, usernamePattern, usernameRule, type Availability } from '../components/UsernameInput';

/** Step 2 of 2: pick a username, which creates the profile. */
export function WelcomePage() {
	const save = useSaveProfile();
	const navigate = useNavigate();
	const [availability, setAvailability] = useState<Availability>('unknown');
	const form = useForm({
		initialValues: { username: '', displayName: '' },
		validate: {
			username: (value) => (usernamePattern.test(value.trim()) ? null : `Use ${usernameRule}`),
		},
	});

	const submit = form.onSubmit(({ username, displayName }) =>
		save.mutate(
			{ username: username.trim(), displayName: displayName.trim() || null, links: [] },
			{
				onSuccess: (profile) => navigate(`/u/${encodeURIComponent(profile.username)}`, { replace: true }),
				onError: (error) => {
					if (error instanceof ApiError && error.status === 409) {
						form.setFieldError('username', 'That username is taken.');
					}
				},
			},
		),
	);

	return (
		<AuthCard step="Step 2 of 2" title="Pick a username" description="It's how people find your shelf, and it's yours for good: it can't be changed later.">
			<form onSubmit={submit} noValidate>
				<Stack>
					{save.isError && !(save.error instanceof ApiError && save.error.status === 409) && (
						<Alert color="red" variant="light">
							{errorMessage(save.error)}
						</Alert>
					)}
					<UsernameInput
						autoFocus
						{...form.getInputProps('username')}
						value={form.getValues().username}
						onChange={(value) => form.setFieldValue('username', value)}
						onAvailability={setAvailability}
					/>
					<TextInput
						label="Display name"
						description="Optional. Shown on your shelf instead of the username."
						maxLength={100}
						{...form.getInputProps('displayName')}
					/>
					<Button type="submit" fullWidth loading={save.isPending} disabled={availability === 'taken'}>
						Create my shelf
					</Button>
				</Stack>
			</form>
		</AuthCard>
	);
}
