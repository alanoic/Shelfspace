import { Alert, Anchor, Button, List, PasswordInput, Stack, Text, TextInput, ThemeIcon } from '@mantine/core';
import { useForm } from '@mantine/form';
import { IconCheck, IconX } from '@tabler/icons-react';
import { Link, useNavigate } from 'react-router';
import { errorMessage } from '../api/client';
import { useLogin, useRegister } from '../api/queries';
import { AuthCard } from '../components/AuthCard';

/** ASP.NET Core Identity's default password rules. */
const passwordRules: { label: string; test: (password: string) => boolean }[] = [
	{ label: 'At least 6 characters', test: (p) => p.length >= 6 },
	{ label: 'A lowercase letter', test: (p) => /[a-z]/.test(p) },
	{ label: 'An uppercase letter', test: (p) => /[A-Z]/.test(p) },
	{ label: 'A digit', test: (p) => /\d/.test(p) },
	{ label: 'A symbol, such as ! or #', test: (p) => /[^a-zA-Z0-9]/.test(p) },
];

/** Step 1 of 2: the account. Registering creates no profile, so step 2 (/welcome) picks the username. */
export function RegisterPage() {
	const register = useRegister();
	const login = useLogin();
	const navigate = useNavigate();
	const form = useForm({
		initialValues: { email: '', password: '', confirm: '' },
		validate: {
			email: (value) => (/^\S+@\S+$/.test(value) ? null : 'Enter your email address.'),
			password: (value) => (passwordRules.every((rule) => rule.test(value)) ? null : 'The password does not meet the rules below.'),
			confirm: (value, values) => (value === values.password ? null : 'The passwords differ.'),
		},
	});

	const submit = form.onSubmit(async ({ email, password }) => {
		try {
			await register.mutateAsync({ email, password });
			await login.mutateAsync({ email, password, remember: true });
			navigate('/welcome', { replace: true });
		} catch {
			// The alert below shows the error.
		}
	});

	const error = register.error ?? login.error;
	const password = form.getValues().password;

	return (
		<AuthCard step="Step 1 of 2" title="Create your shelf" description="Start with your email and a password. You'll pick a username next.">
			<form onSubmit={submit} noValidate>
				<Stack>
					{error && (
						<Alert color="red" variant="light">
							{errorMessage(error)}
						</Alert>
					)}
					<TextInput label="Email" type="email" autoComplete="email" autoFocus {...form.getInputProps('email')} />
					<PasswordInput label="Password" autoComplete="new-password" {...form.getInputProps('password')} />
					<List spacing={2} size="xs" center>
						{passwordRules.map((rule) => {
							const ok = rule.test(password);
							return (
								<List.Item
									key={rule.label}
									icon={
										<ThemeIcon size={16} radius="xl" color={ok ? 'teal' : 'gray'} variant={ok ? 'filled' : 'light'}>
											{ok ? <IconCheck size={11} /> : <IconX size={11} />}
										</ThemeIcon>
									}
								>
									<Text fz="xs" c={ok ? undefined : 'dimmed'}>
										{rule.label}
									</Text>
								</List.Item>
							);
						})}
					</List>
					<PasswordInput label="Repeat password" autoComplete="new-password" {...form.getInputProps('confirm')} />
					<Button type="submit" fullWidth loading={register.isPending || login.isPending}>
						Continue
					</Button>
				</Stack>
			</form>
			<Text fz="sm" ta="center" c="dimmed">
				Already have an account?{' '}
				<Anchor component={Link} to="/login">
					Sign in
				</Anchor>
			</Text>
		</AuthCard>
	);
}
