import { Badge, Box, Button, Center, Container, Group, Loader, Paper, Spoiler, Stack, Tabs, Text, Title } from '@mantine/core';
import { IconPencil } from '@tabler/icons-react';
import { useQueryClient, type InfiniteData } from '@tanstack/react-query';
import { useEffect, useMemo, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router';
import { keys, useProfile, useSession, useShelf, useShelfCount } from '../api/queries';
import type { Profile, ShelfItem } from '../api/types';
import { AddDrawer } from '../components/AddDrawer';
import { ItemDialog } from '../components/ItemDialog';
import { LinkChips } from '../components/LinkChips';
import { ShelfView } from '../components/ShelfView';
import { UserAvatar } from '../components/UserAvatar';
import { isMediaKind, media, mediaKinds, viewOf, type MediaKind } from '../media';
import { displayNameOf } from '../profileName';
import { NotFoundPage } from './NotFoundPage';

/**
 * A public profile and its shelves: /u/:username, /u/:username/:media and /u/:username/:media/:itemId (item dialog).
 * The owner sees the same page with edit and add controls.
 */
export function ProfilePage() {
	const params = useParams();
	const username = params.username ?? '';
	const kind: MediaKind = isMediaKind(params.media) ? params.media : 'books';
	const navigate = useNavigate();
	const { data: profile, isPending } = useProfile(username);
	const { data: session } = useSession();
	const isOwner = session?.state === 'ready' && profile != null && session.profile.username.toLowerCase() === profile.username.toLowerCase();

	useEffect(() => {
		if (profile) {
			const displayName = displayNameOf(profile);
			document.title = `${displayName ? `${displayName} (@${profile.username})` : `@${profile.username}`} · Shelfspace`;
		}
		return () => {
			document.title = 'Shelfspace';
		};
	}, [profile]);

	if (isPending) {
		return (
			<Center mih="50vh">
				<Loader />
			</Center>
		);
	}
	if (!profile) {
		return <NotFoundPage title={`No one is called @${username}`} text="Check the spelling, or search for them with Find people at the top." />;
	}
	if (params.media !== undefined && !isMediaKind(params.media)) {
		return <NotFoundPage />;
	}

	const base = `/u/${encodeURIComponent(profile.username)}`;

	return (
		<Container size="xl" py="xl">
			<Stack gap="xl">
				<ProfileHeader profile={profile} isOwner={isOwner} />
				<Tabs value={kind} onChange={(value) => value && navigate(`${base}/${value}`)} keepMounted={false}>
					<Tabs.List mb="lg">
						{mediaKinds.map((value) => (
							<MediaTab key={value} username={profile.username} kind={value} />
						))}
					</Tabs.List>
					{mediaKinds.map((value) => (
						<Tabs.Panel key={value} value={value}>
							<ShelfPanel
								profile={profile}
								kind={value}
								isOwner={isOwner}
								itemId={value === kind ? params.itemId : undefined}
								base={base}
							/>
						</Tabs.Panel>
					))}
				</Tabs>
			</Stack>
		</Container>
	);
}

function MediaTab({ username, kind }: { username: string; kind: MediaKind }) {
	const info = media[kind];
	const { data: count } = useShelfCount(username, kind);
	const Icon = info.icon;
	return (
		<Tabs.Tab
			value={kind}
			color={info.color}
			leftSection={<Icon size={18} />}
			rightSection={
				count !== undefined && (
					<Badge size="sm" variant="light" color={info.color} circle={count < 10}>
						{count}
					</Badge>
				)
			}
		>
			{info.label}
		</Tabs.Tab>
	);
}

function ProfileHeader({ profile, isOwner }: { profile: Profile; isOwner: boolean }) {
	const displayName = displayNameOf(profile);
	const books = useShelfCount(profile.username, 'books').data;
	const videos = useShelfCount(profile.username, 'videos').data;
	const stats = [
		books !== undefined && `${books} ${books === 1 ? 'book' : 'books'}`,
		videos !== undefined && `${videos} ${videos === 1 ? 'film or show' : 'films and shows'}`,
		`joined ${new Date(profile.createdAt).toLocaleDateString(undefined, { month: 'long', year: 'numeric' })}`,
	].filter(Boolean);

	return (
		<Paper p={{ base: 'md', sm: 'xl' }} radius="lg">
			<Group align="flex-start" gap="xl" wrap="nowrap">
				<UserAvatar username={profile.username} displayName={profile.displayName} avatarUrl={profile.avatarUrl} size={112} radius={112} visibleFrom="xs" />
				<UserAvatar username={profile.username} displayName={profile.displayName} avatarUrl={profile.avatarUrl} size={72} radius={72} hiddenFrom="xs" />
				<Stack gap="sm" flex={1} miw={0}>
					<Group justify="space-between" align="flex-start" gap="sm">
						<div style={{ minWidth: 0 }}>
							<Title order={1} fz={{ base: 'h2', sm: 'h1' }}>
								{displayName ?? `@${profile.username}`}
							</Title>
							{displayName && <Text c="dimmed">@{profile.username}</Text>}
						</div>
						{isOwner && (
							<Button component={Link} to="/settings/profile" variant="default" leftSection={<IconPencil size={16} />}>
								Edit profile
							</Button>
						)}
					</Group>
					{profile.bio && (
						<Spoiler maxHeight={96} showLabel="Show more" hideLabel="Show less" maw={720}>
							<Text style={{ whiteSpace: 'pre-line' }}>{profile.bio}</Text>
						</Spoiler>
					)}
					<LinkChips links={profile.links} />
					<Text fz="sm" c="dimmed">
						{stats.join(' · ')}
					</Text>
				</Stack>
			</Group>
		</Paper>
	);
}

interface ShelfPanelProps {
	profile: Profile;
	kind: MediaKind;
	isOwner: boolean;
	itemId: string | undefined;
	base: string;
}

function ShelfPanel({ profile, kind, isOwner, itemId, base }: ShelfPanelProps) {
	const navigate = useNavigate();
	const queryClient = useQueryClient();
	const [adding, setAdding] = useState(false);
	// Keeps the all-statuses list warm: it backs the item dialog and the "On shelf" marks.
	const all = useShelf(profile.username, kind, null);

	const loaded = useMemo(() => {
		const items = new Map<string, ShelfItem>();
		const cached = queryClient.getQueriesData<InfiniteData<{ items: ShelfItem[] }>>({ queryKey: keys.shelf(profile.username, kind) });
		for (const [, data] of cached) {
			data?.pages?.forEach((page) => page.items?.forEach((item) => items.set(item.id, item)));
		}
		return items;
		// `all.data` changes whenever the cached pages do.
		// eslint-disable-next-line react-hooks/exhaustive-deps
	}, [queryClient, profile.username, kind, all.data, itemId]);

	const onShelf = useMemo(() => new Set([...loaded.values()].map((item) => viewOf(item).catalogueId)), [loaded]);

	return (
		<Box>
			<ShelfView
				username={profile.username}
				ownerName={displayNameOf(profile) ?? `@${profile.username}`}
				kind={kind}
				isOwner={isOwner}
				onOpen={(item) => navigate(`${base}/${kind}/${item.id}`)}
				onAdd={() => setAdding(true)}
			/>
			<ItemDialog
				kind={kind}
				itemId={itemId}
				item={itemId ? loaded.get(itemId) : undefined}
				isOwner={isOwner}
				listLoading={all.isPending}
				onClose={() => navigate(`${base}/${kind}`)}
			/>
			{isOwner && <AddDrawer kind={kind} opened={adding} onClose={() => setAdding(false)} onShelf={onShelf} />}
		</Box>
	);
}
