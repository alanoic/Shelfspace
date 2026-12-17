import { Autocomplete, Group, Kbd, Loader, Text } from '@mantine/core';
import { useDebouncedValue, useHotkeys } from '@mantine/hooks';
import { IconSearch } from '@tabler/icons-react';
import { useRef, useState } from 'react';
import { useNavigate } from 'react-router';
import { usePeopleSearch } from '../api/queries';
import { displayNameOf } from '../profileName';
import { UserAvatar } from './UserAvatar';

/**
 * Finds people by username or display name as you type. Picking one opens their shelf; Enter on the text opens
 * the full results page. Ctrl+K (or Cmd+K) focuses it from anywhere.
 */
export function PeopleSearch({ size = 'sm', autoFocus = false }: { size?: 'sm' | 'lg'; autoFocus?: boolean }) {
	const [value, setValue] = useState('');
	const [debounced] = useDebouncedValue(value, 250);
	const { data, isFetching } = usePeopleSearch(debounced, 8);
	const navigate = useNavigate();
	const input = useRef<HTMLInputElement>(null);
	const picked = useRef(false);
	useHotkeys([['mod+K', () => input.current?.focus()]]);

	const people = debounced.trim() ? (data?.items ?? []) : [];
	const byUsername = new Map(people.map((person) => [person.username, person]));

	const open = (username: string) => {
		setValue('');
		input.current?.blur();
		navigate(`/u/${encodeURIComponent(username)}`);
	};

	return (
		<Autocomplete
			ref={input}
			size={size}
			radius="xl"
			autoFocus={autoFocus}
			aria-label="Find people"
			placeholder="Find people"
			value={value}
			onChange={setValue}
			data={people.map((person) => person.username)}
			filter={({ options }) => options}
			limit={8}
			leftSection={<IconSearch size={16} />}
			rightSection={isFetching ? <Loader size="xs" /> : size === 'sm' ? <Kbd size="xs">Ctrl K</Kbd> : null}
			rightSectionWidth={size === 'sm' ? 56 : undefined}
			rightSectionPointerEvents="none"
			onOptionSubmit={(username) => {
				picked.current = true;
				open(username);
			}}
			onKeyDown={(event) => {
				if (event.key === 'Enter' && value.trim()) {
					// Let a highlighted option win; otherwise show all results.
					setTimeout(() => {
						if (!picked.current) {
							const query = value.trim();
							setValue('');
							input.current?.blur();
							navigate(`/people?q=${encodeURIComponent(query)}`);
						}
						picked.current = false;
					}, 0);
				}
			}}
			renderOption={({ option }) => {
				const person = byUsername.get(option.value);
				const displayName = person ? displayNameOf(person) : null;
				return (
					<Group gap="sm" wrap="nowrap">
						<UserAvatar size="sm" username={option.value} displayName={person?.displayName} avatarUrl={person?.avatarUrl} />
						<div>
							<Text fz="sm" fw={500}>
								{displayName ?? `@${option.value}`}
							</Text>
							{displayName && (
								<Text fz="xs" c="dimmed">
									@{option.value}
								</Text>
							)}
						</div>
					</Group>
				);
			}}
			comboboxProps={{ shadow: 'md' }}
		/>
	);
}
