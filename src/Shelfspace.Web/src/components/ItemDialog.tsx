import {
	Alert,
	Badge,
	Box,
	Button,
	Code,
	Divider,
	Grid,
	Group,
	Modal,
	SegmentedControl,
	Select,
	SimpleGrid,
	Spoiler,
	Stack,
	Text,
	Textarea,
	TextInput,
	Title,
} from '@mantine/core';
import { modals } from '@mantine/modals';
import { notifications } from '@mantine/notifications';
import { IconTrash } from '@tabler/icons-react';
import { useState, type ReactNode } from 'react';
import { errorMessage } from '../api/client';
import { useOwnShelfItem, useRemoveShelfItem, useUpdateShelfItem } from '../api/queries';
import { copyFormats, progressStatuses, type CopyFormat, type ProgressStatus, type ShelfItem, type ShelfVideo } from '../api/types';
import { formatLabels, isShelfBook, media, statusInfo, viewOf, type MediaKind } from '../media';
import { Cover } from './Cover';
import { RatingInput, RatingStars } from './RatingStars';
import { StatusBadge } from './StatusBadge';

interface ItemDialogProps {
	kind: MediaKind;
	/** The item as listed on the shelf, when it is loaded. */
	item: ShelfItem | undefined;
	itemId: string | undefined;
	isOwner: boolean;
	/** Whether the shelf list is still loading, so a missing item may yet turn up. */
	listLoading: boolean;
	onClose: () => void;
}

/** An item's details and shelf entry. The owner edits the entry here; visitors only read it. */
export function ItemDialog({ kind, item: listed, itemId, isOwner, listLoading, onClose }: ItemDialogProps) {
	// The owner's own copy carries the private notes, and also works for a direct link to an item not loaded yet.
	const own = useOwnShelfItem(kind, itemId, isOwner);
	const item = own.data ?? listed;
	const opened = itemId !== undefined;

	return (
		<Modal opened={opened} onClose={onClose} size="xl" padding="lg" title={<Badge color={media[kind].color} variant="light">{media[kind].singular}</Badge>}>
			{item ? (
				<ItemDetails key={`${item.id}-${item.updatedAt}`} kind={kind} item={item} isOwner={isOwner} onClose={onClose} />
			) : own.isError || (!isOwner && !listLoading) ? (
				<Text c="dimmed">This item is not on the shelf any more.</Text>
			) : (
				<Text c="dimmed">Loading…</Text>
			)}
		</Modal>
	);
}

function ItemDetails({ kind, item, isOwner, onClose }: { kind: MediaKind; item: ShelfItem; isOwner: boolean; onClose: () => void }) {
	const view = viewOf(item);
	const info = media[kind];

	return (
		<Grid gap="xl">
			<Grid.Col span={{ base: 12, sm: 4 }}>
				<Box maw={220} mx="auto" style={{ aspectRatio: '2 / 3', borderRadius: 'var(--mantine-radius-sm)', overflow: 'hidden', boxShadow: 'var(--mantine-shadow-md)' }}>
					<Cover src={view.cover} title={view.title} color={info.color} />
				</Box>
			</Grid.Col>
			<Grid.Col span={{ base: 12, sm: 8 }}>
				<Stack gap="md">
					<CatalogueDetails item={item} />
					<Divider label="On the shelf" labelPosition="left" />
					{isOwner ? <EntryEditor kind={kind} item={item} onClose={onClose} /> : <EntrySummary item={item} />}
				</Stack>
			</Grid.Col>
		</Grid>
	);
}

function CatalogueDetails({ item }: { item: ShelfItem }) {
	if (isShelfBook(item)) {
		const { book } = item;
		const facts: [string, string | null | undefined][] = [
			['Published', [book.publisher, book.publishedDate].filter(Boolean).join(', ')],
			['Pages', book.pageCount ? String(book.pageCount) : null],
			['Language', book.language],
		];
		return (
			<Stack gap="xs">
				<div>
					<Title order={2} fz="h3">
						{book.title ?? 'Untitled'}
					</Title>
					{book.subtitle && <Text c="dimmed">{book.subtitle}</Text>}
					{book.authors.length > 0 && <Text fw={500}>{book.authors.join(', ')}</Text>}
				</div>
				<Tags values={book.categories} />
				{book.description && <Description text={book.description} />}
				<Facts facts={facts} id={book.isbn13 ?? book.isbn10} idLabel="ISBN" />
			</Stack>
		);
	}

	const { video } = item as ShelfVideo;
	const facts: [string, string | null | undefined][] = [
		['Directed by', video.directors.join(', ')],
		['Starring', video.actors.slice(0, 4).join(', ')],
		[video.type === 'Series' ? 'Seasons' : 'Runtime', video.type === 'Series' ? (video.totalSeasons?.toString() ?? null) : video.runtimeMinutes ? `${video.runtimeMinutes} min` : null],
		['Language', video.languages.join(', ')],
	];
	return (
		<Stack gap="xs">
			<div>
				<Title order={2} fz="h3">
					{video.title ?? 'Untitled'}
				</Title>
				<Text c="dimmed">{[video.year, video.type === 'Series' ? 'Series' : 'Film'].filter(Boolean).join(' · ')}</Text>
			</div>
			<Tags values={video.genres} />
			{video.plot && <Description text={video.plot} />}
			<Facts facts={facts} id={video.imdbId} idLabel="IMDb" />
		</Stack>
	);
}

function Tags({ values }: { values: string[] }) {
	if (values.length === 0) {
		return null;
	}
	return (
		<Group gap={6}>
			{values.slice(0, 6).map((value) => (
				<Badge key={value} variant="default" tt="none" fw={500}>
					{value}
				</Badge>
			))}
		</Group>
	);
}

function Description({ text }: { text: string }) {
	// Google Books descriptions can carry simple HTML; show them as plain text.
	const plain = new DOMParser().parseFromString(text, 'text/html').body.textContent ?? text;
	return (
		<Spoiler maxHeight={110} showLabel="Show more" hideLabel="Show less">
			<Text fz="sm" style={{ whiteSpace: 'pre-line' }}>
				{plain}
			</Text>
		</Spoiler>
	);
}

function Facts({ facts, id, idLabel }: { facts: [string, string | null | undefined][]; id: string | null | undefined; idLabel: string }) {
	const shown = facts.filter(([, value]) => value);
	return (
		<SimpleGrid cols={2} spacing={4} verticalSpacing={4} style={{ gridTemplateColumns: 'max-content 1fr' }}>
			{shown.map(([label, value]) => (
				<FactRow key={label} label={label} value={<Text fz="sm">{value}</Text>} />
			))}
			{id && <FactRow label={idLabel} value={<Code>{id}</Code>} />}
		</SimpleGrid>
	);
}

function FactRow({ label, value }: { label: string; value: ReactNode }) {
	return (
		<>
			<Text fz="sm" c="dimmed" pr="md">
				{label}
			</Text>
			{value}
		</>
	);
}

function EntrySummary({ item }: { item: ShelfItem }) {
	const dates = [item.startedOn && `Started ${formatDate(item.startedOn)}`, item.finishedOn && `Finished ${formatDate(item.finishedOn)}`].filter(Boolean);
	return (
		<Stack gap="xs">
			<Group gap="sm">
				<StatusBadge status={item.status} />
				<Badge variant="default" tt="none" fw={500}>
					{formatLabels[item.format]}
				</Badge>
				{item.rating && <RatingStars value={item.rating} showNumber />}
			</Group>
			{dates.length > 0 && (
				<Text fz="sm" c="dimmed">
					{dates.join(' · ')}
				</Text>
			)}
			<Text fz="xs" c="dimmed">
				Added {new Date(item.addedAt).toLocaleDateString()}
			</Text>
		</Stack>
	);
}

function EntryEditor({ kind, item, onClose }: { kind: MediaKind; item: ShelfItem; onClose: () => void }) {
	const update = useUpdateShelfItem(kind);
	const remove = useRemoveShelfItem(kind);
	const [status, setStatus] = useState<ProgressStatus>(item.status);
	const [format, setFormat] = useState<CopyFormat>(item.format);
	const [rating, setRating] = useState<number | null>(item.rating ?? null);
	const [startedOn, setStartedOn] = useState(item.startedOn ?? '');
	const [finishedOn, setFinishedOn] = useState(item.finishedOn ?? '');
	const [notes, setNotes] = useState(item.notes ?? '');

	const changed =
		status !== item.status ||
		format !== item.format ||
		rating !== (item.rating ?? null) ||
		startedOn !== (item.startedOn ?? '') ||
		finishedOn !== (item.finishedOn ?? '') ||
		notes !== (item.notes ?? '');
	const datesWrong = startedOn !== '' && finishedOn !== '' && finishedOn < startedOn;

	const save = () =>
		update.mutate(
			{
				id: item.id,
				request: { status, format, rating, notes: notes.trim() || null, startedOn: startedOn || null, finishedOn: finishedOn || null },
			},
			{ onSuccess: () => notifications.show({ message: 'Saved', color: 'teal' }) },
		);

	const confirmRemove = () =>
		modals.openConfirmModal({
			title: 'Remove from your shelf?',
			children: <Text fz="sm">“{viewOf(item).title}” and your notes on it will be removed. You can add it again later.</Text>,
			labels: { confirm: 'Remove', cancel: 'Keep it' },
			confirmProps: { color: 'red' },
			onConfirm: () =>
				remove.mutate(item.id, {
					onSuccess: () => {
						notifications.show({ message: 'Removed from your shelf' });
						onClose();
					},
					onError: (error) => notifications.show({ color: 'red', message: errorMessage(error) }),
				}),
		});

	return (
		<Stack gap="sm">
			{update.isError && (
				<Alert color="red" variant="light">
					{errorMessage(update.error)}
				</Alert>
			)}
			<Group grow align="flex-end">
				<Select
					label="Status"
					value={status}
					onChange={(value) => value && setStatus(value as ProgressStatus)}
					data={progressStatuses.map((value) => ({ value, label: statusInfo[value].label }))}
					allowDeselect={false}
				/>
				<div>
					<Text fz="sm" fw={500} mb={4}>
						Format
					</Text>
					<SegmentedControl
						fullWidth
						value={format}
						onChange={(value) => setFormat(value as CopyFormat)}
						data={copyFormats.map((value) => ({ value, label: formatLabels[value] }))}
					/>
				</div>
			</Group>
			<RatingInput label="Rating" value={rating} onChange={setRating} />
			<Group grow>
				<TextInput type="date" label="Started" value={startedOn} onChange={(event) => setStartedOn(event.currentTarget.value)} />
				<TextInput
					type="date"
					label="Finished"
					value={finishedOn}
					onChange={(event) => setFinishedOn(event.currentTarget.value)}
					error={datesWrong ? 'Before the start date' : undefined}
				/>
			</Group>
			<Textarea
				label="Notes"
				description="Only you can see these."
				autosize
				minRows={2}
				maxRows={8}
				maxLength={2000}
				value={notes}
				onChange={(event) => setNotes(event.currentTarget.value)}
			/>
			<Group justify="space-between" mt="xs">
				<Button variant="subtle" color="red" leftSection={<IconTrash size={16} />} onClick={confirmRemove} loading={remove.isPending}>
					Remove from shelf
				</Button>
				<Button onClick={save} disabled={!changed || datesWrong} loading={update.isPending}>
					Save changes
				</Button>
			</Group>
			<Text fz="xs" c="dimmed">
				Added {new Date(item.addedAt).toLocaleDateString()}
			</Text>
		</Stack>
	);
}

function formatDate(value: string) {
	return new Date(`${value}T00:00:00`).toLocaleDateString();
}
