import { Alert, Anchor, Button, Checkbox, PasswordInput, Stack, Text, TextInput } from '@mantine/core';
import { useForm } from '@mantine/form';
import { Link, useNavigate, useSearchParams } from 'react-router';
import { errorMessage } from '../api/client';
import { useLogin } from '../api/queries';
import { AuthCard } from '../components/AuthCard';

export function LoginPage() {
	const login = useLogin();
	const navigate = useNavigate();
	const [params] = useSearchParams();
	const form = useForm({
		initialValues: { email: '', password: '', remember: true },
		validate: {
			email: (value) => (/^\S+@\S+$/.test(value) ? null : 'Enter your email address.'),
			password: (value) => (value ? null : 'Enter your password.'),
		},
	});

	const submit = form.onSubmit((values) =>
		login.mutate(values, {
			// The guards send users without a profile on to the username step.
			onSuccess: () => navigate(params.get('next') ?? '/', { replace: true }),
		}),
	);

	return (
		<AuthCard title="Welcome back" description="Sign in to your shelf.">
			<form onSubmit={submit} noValidate>
				<Stack>
					{login.isError && (
						<Alert color="red" variant="light">
							{errorMessage(login.error)}
						</Alert>
					)}
					<TextInput label="Email" type="email" autoComplete="email" autoFocus {...form.getInputProps('email')} />
					<PasswordInput label="Password" autoComplete="current-password" {...form.getInputProps('password')} />
					<Checkbox label="Keep me signed in" {...form.getInputProps('remember', { type: 'checkbox' })} />
					<Button type="submit" fullWidth loading={login.isPending}>
						Sign in
					</Button>
				</Stack>
			</form>
			<Text fz="sm" ta="center" c="dimmed">
				New here?{' '}
				<Anchor component={Link} to="/register">
					Create an account
				</Anchor>
			</Text>
		</AuthCard>
	);
}
