import type React from 'react';
import {
	Alert,
	Box,
	Button,
	Center,
	Chip,
	Group,
	Loader,
	SegmentedControl,
	SimpleGrid,
	Skeleton,
	Stack,
	Table,
	Text,
	Tooltip,
	VisuallyHidden,
} from '@mantine/core';
import { useLocalStorage } from '@mantine/hooks';
import { IconLayoutGrid, IconList, IconPlus } from '@tabler/icons-react';
import { useState } from 'react';
import { errorMessage } from '../api/client';
import { useShelf } from '../api/queries';
import { progressStatuses, type ProgressStatus, type ShelfItem } from '../api/types';
import { formatLabels, media, statusInfo, viewOf, type MediaKind } from '../media';
import { Cover } from './Cover';
import { AddTile, CoverTile } from './CoverTile';
import { EmptyState } from './EmptyState';
import { RatingStars } from './RatingStars';
import { StatusBadge } from './StatusBadge';

interface ShelfViewProps {
	username: string;
	/** The name to use in "Nothing on X's shelf yet". */
	ownerName: string;
	kind: MediaKind;
	isOwner: boolean;
	onOpen: (item: ShelfItem) => void;
	onAdd: () => void;
}

/** One shelf of a profile: status filter, grid or list, and "Load more". */
export function ShelfView({ username, ownerName, kind, isOwner, onOpen, onAdd }: ShelfViewProps) {
	const info = media[kind];
	const [status, setStatus] = useState<ProgressStatus | null>(null);
	const [layout, setLayout] = useLocalStorage<'grid' | 'list'>({ key: 'shelfspace-shelf-layout', defaultValue: 'grid' });
	const shelf = useShelf(username, kind, status);
	const items: ShelfItem[] = shelf.data?.pages.flatMap((page): ShelfItem[] => page.items) ?? [];
	const total = shelf.data?.pages[0]?.totalCount ?? 0;
	const Icon = info.icon;

	return (
		<Stack gap="lg">
			<Group justify="space-between" gap="sm">
				<Chip.Group value={status ?? 'all'} onChange={(value) => setStatus(value === 'all' ? null : (value as ProgressStatus))}>
					<Group gap={6}>
						<Chip value="all" size="sm" variant="light">
							All
						</Chip>
						{progressStatuses.map((value) => (
							<Chip key={value} value={value} size="sm" variant="light" color={statusInfo[value].color}>
								{statusInfo[value].label}
							</Chip>
						))}
					</Group>
				</Chip.Group>
				<Group gap="xs">
					<SegmentedControl
						size="xs"
						value={layout}
						onChange={(value) => setLayout(value as 'grid' | 'list')}
						data={[
							{
								value: 'grid',
								label: (
									<Tooltip label="Covers">
										<Center>
											<IconLayoutGrid size={16} />
											<VisuallyHidden>Covers</VisuallyHidden>
										</Center>
									</Tooltip>
								),
							},
							{
								value: 'list',
								label: (
									<Tooltip label="List">
										<Center>
											<IconList size={16} />
											<VisuallyHidden>List</VisuallyHidden>
										</Center>
									</Tooltip>
								),
							},
						]}
					/>
					{isOwner && (
						<Button size="xs" color={info.color} leftSection={<IconPlus size={14} />} onClick={onAdd}>
							{info.addLabel}
						</Button>
					)}
				</Group>
			</Group>

			{shelf.isPending ? (
				<ShelfSkeleton />
			) : shelf.isError ? (
				<Alert color="red" variant="light">
					{errorMessage(shelf.error)}
				</Alert>
			) : items.length === 0 && !(isOwner && layout === 'grid' && status === null) ? (
				<EmptyState
					icon={Icon}
					color={info.color}
					title={
						status
							? `No ${info.label.toLowerCase()} marked “${statusInfo[status].label}”`
							: isOwner
								? `Your ${info.label.toLowerCase()} shelf is empty`
								: `Nothing on ${ownerName}'s ${info.label.toLowerCase()} shelf yet`
					}
					action={
						isOwner && (
							<Button mt="sm" color={info.color} leftSection={<IconPlus size={16} />} onClick={onAdd}>
								{info.addLabel}
							</Button>
						)
					}
				/>
			) : layout === 'grid' ? (
				<SimpleGrid cols={{ base: 2, xs: 3, sm: 4, md: 5, lg: 6 }} spacing="lg" verticalSpacing="xl">
					{isOwner && status === null && <AddTile label={info.addLabel} color={info.color} icon={<IconPlus size={28} />} onClick={onAdd} />}
					{items.map((item) => {
						const view = viewOf(item);
						return (
							<CoverTile
								key={item.id}
								title={view.title}
								subtitle={view.subtitle}
								cover={view.cover}
								color={info.color}
								marker={
									<Tooltip label={statusInfo[item.status].label}>
										<Box
											w={8}
											h={8}
											style={{ borderRadius: '50%', flexShrink: 0 }}
											bg={`${statusInfo[item.status].color}.6`}
											aria-label={statusInfo[item.status].label}
										/>
									</Tooltip>
								}
								onClick={() => onOpen(item)}
							/>
						);
					})}
				</SimpleGrid>
			) : (
				<Table.ScrollContainer minWidth={640}>
					<Table highlightOnHover verticalSpacing="xs">
						<Table.Thead>
							<Table.Tr>
								<Table.Th w={48} />
								<Table.Th>Title</Table.Th>
								<Table.Th>Status</Table.Th>
								<Table.Th>Format</Table.Th>
								<Table.Th>Rating</Table.Th>
								<Table.Th>Added</Table.Th>
							</Table.Tr>
						</Table.Thead>
						<Table.Tbody>
							{items.map((item) => {
								const view = viewOf(item);
								return (
									<Table.Tr key={item.id} onClick={() => onOpen(item)} style={{ cursor: 'pointer' }}>
										<Table.Td>
											<Box w={32} style={{ aspectRatio: '2 / 3', overflow: 'hidden', borderRadius: 4 }}>
												<Cover src={view.cover} title="" color={info.color} />
											</Box>
										</Table.Td>
										<Table.Td>
											<Text
												fz="sm"
												fw={600}
												component="button"
												onClick={(event: React.MouseEvent) => {
													event.stopPropagation();
													onOpen(item);
												}}
												style={{ background: 'none', border: 0, padding: 0, color: 'inherit', textAlign: 'start', cursor: 'pointer' }}
											>
												{view.title}
											</Text>
											<Text fz="xs" c="dimmed">
												{view.subtitle}
											</Text>
										</Table.Td>
										<Table.Td>
											<StatusBadge status={item.status} size="sm" />
										</Table.Td>
										<Table.Td>
											<Text fz="sm">{formatLabels[item.format]}</Text>
										</Table.Td>
										<Table.Td>{item.rating ? <RatingStars value={item.rating} size="xs" /> : <Text c="dimmed">–</Text>}</Table.Td>
										<Table.Td>
											<Text fz="sm" c="dimmed">
												{new Date(item.addedAt).toLocaleDateString()}
											</Text>
										</Table.Td>
									</Table.Tr>
								);
							})}
						</Table.Tbody>
					</Table>
				</Table.ScrollContainer>
			)}

			{shelf.hasNextPage && (
				<Center>
					<Button variant="default" onClick={() => shelf.fetchNextPage()} loading={shelf.isFetchingNextPage}>
						Load more ({total - items.length} left)
					</Button>
				</Center>
			)}
			{shelf.isFetching && !shelf.isPending && !shelf.isFetchingNextPage && (
				<Center>
					<Loader size="sm" />
				</Center>
			)}
		</Stack>
	);
}

function ShelfSkeleton() {
	return (
		<SimpleGrid cols={{ base: 2, xs: 3, sm: 4, md: 5, lg: 6 }} spacing="lg" verticalSpacing="xl">
			{Array.from({ length: 6 }, (_, index) => (
				<Stack key={index} gap={6}>
					<Skeleton style={{ aspectRatio: '2 / 3' }} h="auto" />
					<Skeleton h={12} w="80%" />
					<Skeleton h={10} w="50%" />
				</Stack>
			))}
		</SimpleGrid>
	);
}
