import { Box, Button, Container, Group, Stack, Text, ThemeIcon, Title } from '@mantine/core';
import { IconArrowRight } from '@tabler/icons-react';
import { Link } from 'react-router';
import { useSession } from '../api/queries';
import { Logo } from '../components/Logo';
import { PeopleSearch } from '../components/PeopleSearch';
import { media, mediaKinds } from '../media';

export function StartPage() {
	const { data: session } = useSession();
	const profile = session?.state === 'ready' ? session.profile : null;

	return (
		<Container size="sm" py={{ base: 48, sm: 96 }}>
			<Stack align="center" gap="xl" ta="center">
				<Logo size="xl" />
				<Title order={1} fz={{ base: 28, sm: 40 }} maw={560}>
					Everything you read and watch, on one shelf.
				</Title>
				<Text c="dimmed" maw={480}>
					Keep track of your books, films and shows, what you've finished and what's next, and see what other people have on theirs.
				</Text>
				<Group gap="xs" justify="center">
					{mediaKinds.map((kind) => {
						const { icon: Icon, label, color } = media[kind];
						return (
							<Group key={kind} gap={6}>
								<ThemeIcon size="sm" variant="light" color={color}>
									<Icon size={14} />
								</ThemeIcon>
								<Text fz="sm">{label}</Text>
							</Group>
						);
					})}
					<Text fz="sm" c="dimmed">
						· games soon
					</Text>
				</Group>
				<Box w="100%" maw={480}>
					<PeopleSearch size="lg" />
				</Box>
				{profile ? (
					<Button component={Link} to={`/u/${encodeURIComponent(profile.username)}`} size="md" rightSection={<IconArrowRight size={18} />}>
						Go to your shelf
					</Button>
				) : (
					session?.state === 'signedOut' && (
						<Group>
							<Button component={Link} to="/register" size="md">
								Create your shelf
							</Button>
							<Button component={Link} to="/login" size="md" variant="default">
								Sign in
							</Button>
						</Group>
					)
				)}
			</Stack>
		</Container>
	);
}
