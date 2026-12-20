import { Loader, TextInput, type TextInputProps } from '@mantine/core';
import { useDebouncedValue } from '@mantine/hooks';
import { IconAt, IconCheck, IconX } from '@tabler/icons-react';
import { useEffect, useState } from 'react';
import { isUsernameFree } from '../api/queries';

export const usernamePattern = /^[A-Za-z0-9._-]{3,30}$/;
export const usernameRule = '3 to 30 letters, digits, dots, dashes or underscores.';

export type Availability = 'unknown' | 'checking' | 'free' | 'taken';

interface UsernameInputProps extends Omit<TextInputProps, 'onChange'> {
	value: string;
	onChange: (value: string) => void;
	onAvailability?: (availability: Availability) => void;
}

/** A username field that checks, as you type, whether the name is free. */
export function UsernameInput({ value, onChange, onAvailability, error, ...props }: UsernameInputProps) {
	const [debounced] = useDebouncedValue(value.trim(), 350);
	const [checked, setChecked] = useState<{ name: string; free: boolean } | null>(null);
	const valid = usernamePattern.test(debounced);

	useEffect(() => {
		if (!valid) {
			return;
		}
		let cancelled = false;
		isUsernameFree(debounced)
			.then((free) => !cancelled && free !== undefined && setChecked({ name: debounced, free }))
			.catch(() => undefined);
		return () => {
			cancelled = true;
		};
	}, [debounced, valid]);

	let availability: Availability = 'unknown';
	if (valid && debounced === value.trim()) {
		availability = checked?.name === debounced ? (checked.free ? 'free' : 'taken') : 'checking';
	}
	useEffect(() => onAvailability?.(availability), [availability, onAvailability]);

	const right =
		availability === 'checking' ? (
			<Loader size="xs" />
		) : availability === 'free' ? (
			<IconCheck size={16} color="var(--mantine-color-teal-6)" />
		) : availability === 'taken' ? (
			<IconX size={16} color="var(--mantine-color-red-6)" />
		) : null;

	return (
		<TextInput
			label="Username"
			autoComplete="username"
			leftSection={<IconAt size={16} />}
			rightSection={right}
			value={value}
			onChange={(event) => onChange(event.currentTarget.value)}
			description={`Your shelf will be at /u/${value.trim() || 'username'}. You can't change it later.`}
			error={error ?? (availability === 'taken' ? 'That username is taken.' : undefined)}
			{...props}
		/>
	);
}
