import { ActionIcon, AppShell, Box, Container, Group } from '@mantine/core';
import { IconSearch } from '@tabler/icons-react';
import { Link, Outlet, useLocation } from 'react-router';
import { ColorSchemeToggle } from './ColorSchemeToggle';
import { Logo } from './Logo';
import { PeopleSearch } from './PeopleSearch';
import { UserMenu } from './UserMenu';

/** The frame of every page: header with logo, people search, theme switch and account menu. */
export function AppLayout() {
	const { pathname } = useLocation();
	// The start page has its own big search box.
	const showSearch = pathname !== '/' && pathname !== '/people';

	return (
		<AppShell header={{ height: 64 }} padding={0}>
			<AppShell.Header>
				<Container size="xl" h="100%">
					<Group h="100%" justify="space-between" wrap="nowrap" gap="md">
						<Logo />
						<Box flex={1} maw={420} visibleFrom="sm">
							{showSearch && <PeopleSearch />}
						</Box>
						<Group gap="xs" wrap="nowrap">
							{showSearch && (
								<ActionIcon component={Link} to="/people" variant="default" size="lg" aria-label="Find people" hiddenFrom="sm">
									<IconSearch size={18} />
								</ActionIcon>
							)}
							<ColorSchemeToggle />
							<UserMenu />
						</Group>
					</Group>
				</Container>
			</AppShell.Header>
			<AppShell.Main>
				<Outlet />
			</AppShell.Main>
		</AppShell>
	);
}
