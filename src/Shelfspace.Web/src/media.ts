import { IconBook2, IconMovie, type Icon } from '@tabler/icons-react';
import type { CopyFormat, ProgressStatus, ShelfBook, ShelfItem, ShelfVideo } from './api/types';
import { mediaColors } from './theme';

/** The media types a shelf holds. A new type (games, music) is one more entry here plus its API calls. */
export type MediaKind = 'books' | 'videos';

export interface MediaInfo {
	kind: MediaKind;
	/** The tab and heading, such as "Books". */
	label: string;
	/** One item, lower case, such as "book". */
	singular: string;
	/** The add button, such as "Add book". */
	addLabel: string;
	color: string;
	icon: Icon;
}

export const media: Record<MediaKind, MediaInfo> = {
	books: { kind: 'books', label: 'Books', singular: 'book', addLabel: 'Add book', color: mediaColors.books, icon: IconBook2 },
	videos: {
		kind: 'videos',
		label: 'Films and shows',
		singular: 'film or show',
		addLabel: 'Add film or show',
		color: mediaColors.videos,
		icon: IconMovie,
	},
};

export const mediaKinds = Object.keys(media) as MediaKind[];

export function isMediaKind(value: string | undefined): value is MediaKind {
	return value !== undefined && value in media;
}

/** What a shelf tile and list row show, whatever the media type. */
export interface ItemView {
	title: string;
	/** The author(s) or the year and type. */
	subtitle: string;
	cover: string | null;
	/** The catalogue id: a book source id or an IMDb id. */
	catalogueId: string;
}

export function isShelfBook(item: ShelfItem): item is ShelfBook {
	return 'book' in item;
}

export function viewOf(item: ShelfItem): ItemView {
	if (isShelfBook(item)) {
		const { book } = item;
		return {
			title: book.title ?? 'Untitled',
			subtitle: book.authors.join(', ') || (book.publishedDate?.slice(0, 4) ?? ''),
			cover: book.thumbnail ?? book.smallThumbnail ?? null,
			catalogueId: book.id,
		};
	}
	const { video } = item as ShelfVideo;
	return {
		title: video.title ?? 'Untitled',
		subtitle: [video.year, video.type === 'Series' ? 'Series' : 'Film'].filter(Boolean).join(' · '),
		cover: video.poster ?? null,
		catalogueId: video.imdbId,
	};
}

export const statusInfo: Record<ProgressStatus, { label: string; color: string }> = {
	NotStarted: { label: 'Not started', color: 'gray' },
	InProgress: { label: 'In progress', color: 'blue' },
	OnHold: { label: 'On hold', color: 'yellow' },
	Finished: { label: 'Finished', color: 'green' },
	Abandoned: { label: 'Abandoned', color: 'red' },
};

export const formatLabels: Record<CopyFormat, string> = {
	Physical: 'Physical',
	Digital: 'Digital',
};
