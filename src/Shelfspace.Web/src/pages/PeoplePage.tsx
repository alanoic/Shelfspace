import { Alert, Card, Center, Container, Group, Loader, SimpleGrid, Stack, Text, TextInput, Title } from '@mantine/core';
import { useDebouncedValue } from '@mantine/hooks';
import { IconSearch, IconUserSearch } from '@tabler/icons-react';
import { useEffect, useState } from 'react';
import { Link, useSearchParams } from 'react-router';
import { errorMessage } from '../api/client';
import { usePeopleSearch } from '../api/queries';
import { EmptyState } from '../components/EmptyState';
import { UserAvatar } from '../components/UserAvatar';
import { displayNameOf } from '../profileName';

/** All profiles matching a search, as cards. */
export function PeoplePage() {
	const [params, setParams] = useSearchParams();
	const query = params.get('q')?.trim() ?? '';
	const [text, setText] = useState(query);
	const [debounced] = useDebouncedValue(text.trim(), 300);
	const { data, isPending, isError, error } = usePeopleSearch(query, 48);

	// The box drives the address, so results can be linked and the back button works.
	useEffect(() => {
		if (debounced !== query) {
			setParams(debounced ? { q: debounced } : {}, { replace: true });
		}
	}, [debounced, query, setParams]);

	return (
		<Container size="lg" py="xl">
			<Title order={2} mb="md">
				Find people
			</Title>
			<TextInput
				size="md"
				radius="xl"
				mb="lg"
				maw={480}
				leftSection={<IconSearch size={18} />}
				placeholder="Username or name"
				aria-label="Find people"
				value={text}
				onChange={(event) => setText(event.currentTarget.value)}
				autoFocus={!query}
			/>
			{!query ? (
				<EmptyState icon={IconUserSearch} title="Search for someone" text="Type part of a username or a name." />
			) : isPending ? (
				<Center py="xl">
					<Loader />
				</Center>
			) : isError ? (
				<Alert color="red" variant="light">
					{errorMessage(error)}
				</Alert>
			) : data.items.length === 0 ? (
				<EmptyState icon={IconUserSearch} title={`Nobody matches “${query}”`} text="Check the spelling, or try part of the name." />
			) : (
				<Stack>
					<Text c="dimmed" fz="sm">
						{data.totalCount === 1 ? '1 person' : `${data.totalCount} people`}
						{data.totalCount > data.items.length && `, showing the first ${data.items.length}`}
					</Text>
					<SimpleGrid cols={{ base: 1, xs: 2, md: 3 }}>
						{data.items.map((person) => (
							<Card key={person.username} component={Link} to={`/u/${encodeURIComponent(person.username)}`} padding="md">
								<Group wrap="nowrap">
									<UserAvatar size="lg" username={person.username} displayName={person.displayName} avatarUrl={person.avatarUrl} />
									<div style={{ minWidth: 0 }}>
										<Text fw={600} truncate="end">
											{displayNameOf(person) ?? `@${person.username}`}
										</Text>
										{displayNameOf(person) && (
											<Text fz="sm" c="dimmed" truncate="end">
												@{person.username}
											</Text>
										)}
										<Text fz="xs" c="dimmed" mt={4}>
											{person.bookCount === 1 ? '1 book' : `${person.bookCount} books`} · {person.videoCount === 1 ? '1 film or show' : `${person.videoCount} films and shows`}
										</Text>
									</div>
								</Group>
							</Card>
						))}
					</SimpleGrid>
				</Stack>
			)}
		</Container>
	);
}
