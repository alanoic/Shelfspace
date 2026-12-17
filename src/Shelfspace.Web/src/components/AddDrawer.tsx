import {
	Alert,
	Box,
	Button,
	Center,
	Collapse,
	Drawer,
	Group,
	Loader,
	NumberInput,
	SegmentedControl,
	Select,
	Skeleton,
	Stack,
	Text,
	TextInput,
} from '@mantine/core';
import { useDebouncedValue } from '@mantine/hooks';
import { notifications } from '@mantine/notifications';
import { IconCheck, IconPlus, IconSearch } from '@tabler/icons-react';
import { useState } from 'react';
import { ApiError, errorMessage } from '../api/client';
import { useAddShelfItem, useBookSearch, useVideoSearch, type AddEntry, type BookSearchField } from '../api/queries';
import { copyFormats, progressStatuses, type Book, type CopyFormat, type ProgressStatus, type VideoSummary, type VideoType } from '../api/types';
import { formatLabels, media, statusInfo, type MediaKind } from '../media';
import { Cover } from './Cover';
import { EmptyState } from './EmptyState';
import { RatingInput } from './RatingStars';

interface AddDrawerProps {
	kind: MediaKind;
	opened: boolean;
	onClose: () => void;
	/** Catalogue ids already on the shelf, to mark results "On shelf". */
	onShelf: Set<string>;
}

/** A side panel to search the catalogue and add items, several in a row, while the shelf stays in view. */
export function AddDrawer({ kind, opened, onClose, onShelf }: AddDrawerProps) {
	const info = media[kind];
	return (
		<Drawer opened={opened} onClose={onClose} position="right" size="md" title={<Text fw={700}>{info.addLabel}</Text>}>
			{kind === 'books' ? <BookSearch onShelf={onShelf} /> : <VideoSearch onShelf={onShelf} />}
		</Drawer>
	);
}

interface Result {
	id: string;
	title: string;
	subtitle: string;
	cover: string | null;
}

function bookResult(book: Book): Result {
	return {
		id: book.id,
		title: book.title ?? 'Untitled',
		subtitle: [book.authors.join(', '), book.publishedDate?.slice(0, 4)].filter(Boolean).join(' · '),
		cover: book.smallThumbnail ?? book.thumbnail ?? null,
	};
}

function videoResult(video: VideoSummary): Result {
	return {
		id: video.imdbId,
		title: video.title ?? 'Untitled',
		subtitle: [video.year, video.type === 'Series' ? 'Series' : 'Film'].filter(Boolean).join(' · '),
		cover: video.poster ?? null,
	};
}

function BookSearch({ onShelf }: { onShelf: Set<string> }) {
	const [field, setField] = useState<BookSearchField>('Title');
	const [text, setText] = useState('');
	const [debounced] = useDebouncedValue(text, 400);
	// Ten or thirteen digits (with optional dashes) can only be an ISBN.
	const looksLikeIsbn = /^[\d-]{10,17}[\dXx]?$/.test(debounced.trim()) && debounced.replace(/[^\dXx]/g, '').length >= 10;
	const effectiveField = looksLikeIsbn ? 'Isbn' : field;
	const search = useBookSearch(effectiveField, debounced);

	return (
		<Stack>
			<SegmentedControl
				value={effectiveField}
				onChange={(value) => setField(value as BookSearchField)}
				data={[
					{ value: 'Title', label: 'Title' },
					{ value: 'Author', label: 'Author' },
					{ value: 'Isbn', label: 'ISBN' },
				]}
			/>
			<TextInput
				data-autofocus
				leftSection={<IconSearch size={16} />}
				placeholder={effectiveField === 'Author' ? 'Ursula K. Le Guin' : effectiveField === 'Isbn' ? '978…' : 'The Left Hand of Darkness'}
				value={text}
				onChange={(event) => setText(event.currentTarget.value)}
				aria-label="Search books"
			/>
			<Results
				kind="books"
				query={debounced.trim()}
				loading={search.isFetching}
				error={search.error}
				results={search.data?.map(bookResult)}
				onShelf={onShelf}
				emptyHint="Check the spelling, or search by author or ISBN instead."
			/>
		</Stack>
	);
}

function VideoSearch({ onShelf }: { onShelf: Set<string> }) {
	const [text, setText] = useState('');
	const [type, setType] = useState<VideoType | 'all'>('all');
	const [year, setYear] = useState<number | string>('');
	const [debounced] = useDebouncedValue(text, 400);
	const yearValue = typeof year === 'number' && year >= 1870 && year <= 2200 ? year : null;
	const search = useVideoSearch(debounced, type === 'all' ? null : type, yearValue);
	const results = search.data?.pages.flat().map(videoResult);

	return (
		<Stack>
			<TextInput
				data-autofocus
				leftSection={<IconSearch size={16} />}
				placeholder="Title"
				value={text}
				onChange={(event) => setText(event.currentTarget.value)}
				aria-label="Search films and shows"
			/>
			<Group grow>
				<SegmentedControl
					value={type}
					onChange={(value) => setType(value as VideoType | 'all')}
					data={[
						{ value: 'all', label: 'All' },
						{ value: 'Movie', label: 'Films' },
						{ value: 'Series', label: 'Series' },
					]}
				/>
				<NumberInput placeholder="Year (optional)" value={year} onChange={setYear} min={1870} max={2200} hideControls aria-label="Year" />
			</Group>
			<Results
				kind="videos"
				query={debounced.trim()}
				loading={search.isFetching && !search.isFetchingNextPage}
				error={search.error}
				results={results}
				onShelf={onShelf}
				emptyHint="Check the spelling, or leave out the year."
			/>
			{search.hasNextPage && (
				<Center>
					<Button variant="default" onClick={() => search.fetchNextPage()} loading={search.isFetchingNextPage}>
						More results
					</Button>
				</Center>
			)}
		</Stack>
	);
}

interface ResultsProps {
	kind: MediaKind;
	query: string;
	loading: boolean;
	error: Error | null;
	results: Result[] | undefined;
	onShelf: Set<string>;
	emptyHint: string;
}

function Results({ kind, query, loading, error, results, onShelf, emptyHint }: ResultsProps) {
	const [added, setAdded] = useState<Set<string>>(new Set());
	const [open, setOpen] = useState<string | null>(null);

	if (query.length < 2) {
		return (
			<Text c="dimmed" fz="sm" ta="center" py="xl">
				Start typing to search.
			</Text>
		);
	}
	if (loading && !results) {
		return (
			<Stack gap="sm" aria-busy>
				{Array.from({ length: 4 }, (_, index) => (
					<Group key={index} wrap="nowrap">
						<Skeleton w={40} h={60} />
						<Stack gap={6} flex={1}>
							<Skeleton h={12} w="70%" />
							<Skeleton h={10} w="40%" />
						</Stack>
					</Group>
				))}
			</Stack>
		);
	}
	if (error) {
		return (
			<Alert color="red" variant="light">
				{errorMessage(error)}
			</Alert>
		);
	}
	if (!results || results.length === 0) {
		return <EmptyState icon={IconSearch} title={`No matches for “${query}”`} text={emptyHint} />;
	}

	return (
		<Stack gap={0} aria-live="polite">
			{loading && (
				<Center pb="xs">
					<Loader size="xs" />
				</Center>
			)}
			{results.map((result) => {
				const already = onShelf.has(result.id) || added.has(result.id);
				return (
					<Box key={result.id} py="sm" style={{ borderBottom: '1px solid var(--mantine-color-default-border)' }}>
						<Group wrap="nowrap" align="center">
							<Box w={40} style={{ flexShrink: 0, aspectRatio: '2 / 3', overflow: 'hidden', borderRadius: 4 }}>
								<Cover src={result.cover} title="" color={media[kind].color} />
							</Box>
							<Box flex={1} miw={0}>
								<Text fz="sm" fw={600} lineClamp={2}>
									{result.title}
								</Text>
								<Text fz="xs" c="dimmed" truncate="end">
									{result.subtitle}
								</Text>
							</Box>
							{already ? (
								<Button size="compact-sm" variant="light" color="teal" leftSection={<IconCheck size={14} />} disabled>
									On shelf
								</Button>
							) : (
								<Button
									size="compact-sm"
									variant={open === result.id ? 'default' : 'filled'}
									leftSection={open === result.id ? undefined : <IconPlus size={14} />}
									onClick={() => setOpen(open === result.id ? null : result.id)}
								>
									{open === result.id ? 'Cancel' : 'Add'}
								</Button>
							)}
						</Group>
						<Collapse expanded={open === result.id && !already}>
							{open === result.id && (
								<AddForm
									kind={kind}
									result={result}
									onAdded={() => {
										setAdded((current) => new Set(current).add(result.id));
										setOpen(null);
									}}
								/>
							)}
						</Collapse>
					</Box>
				);
			})}
		</Stack>
	);
}

function AddForm({ kind, result, onAdded }: { kind: MediaKind; result: Result; onAdded: () => void }) {
	const add = useAddShelfItem(kind);
	const [entry, setEntry] = useState<AddEntry>({ status: 'NotStarted', format: 'Physical', rating: null });

	const submit = () =>
		add.mutate(
			{ catalogueId: result.id, entry },
			{
				onSuccess: () => {
					notifications.show({ color: 'teal', message: `Added “${result.title}”` });
					onAdded();
				},
				onError: (error) => {
					if (error instanceof ApiError && error.status === 409) {
						onAdded();
					}
				},
			},
		);

	return (
		<Stack gap="xs" pt="sm" pl={56}>
			{add.isError && !(add.error instanceof ApiError && add.error.status === 409) && (
				<Alert color="red" variant="light" p="xs">
					{errorMessage(add.error)}
				</Alert>
			)}
			<Group grow>
				<Select
					size="xs"
					label="Status"
					value={entry.status}
					onChange={(value) => value && setEntry({ ...entry, status: value as ProgressStatus })}
					data={progressStatuses.map((value) => ({ value, label: statusInfo[value].label }))}
					allowDeselect={false}
					comboboxProps={{ withinPortal: true }}
				/>
				<Select
					size="xs"
					label="Format"
					value={entry.format}
					onChange={(value) => value && setEntry({ ...entry, format: value as CopyFormat })}
					data={copyFormats.map((value) => ({ value, label: formatLabels[value] }))}
					allowDeselect={false}
				/>
			</Group>
			<RatingInput label="Rating" value={entry.rating} onChange={(rating) => setEntry({ ...entry, rating })} />
			<Button size="xs" onClick={submit} loading={add.isPending} leftSection={<IconPlus size={14} />}>
				Add to shelf
			</Button>
		</Stack>
	);
}
