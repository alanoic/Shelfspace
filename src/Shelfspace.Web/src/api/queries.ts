import { keepPreviousData, useInfiniteQuery, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type { MediaKind } from '../media';
import { api, ApiError, unwrap } from './client';
import type {
	Profile,
	ProgressStatus,
	SaveProfileRequest,
	ShelfBook,
	ShelfItem,
	ShelfVideo,
	UpdateShelfItemRequest,
	VideoType,
} from './types';

/** Query keys, kept in one place so mutations can refresh exactly what they change. */
export const keys = {
	me: ['me'] as const,
	profile: (username: string) => ['profile', username.toLowerCase()] as const,
	shelf: (username: string, kind: MediaKind) => ['shelf', username.toLowerCase(), kind] as const,
	shelfAll: ['shelf'] as const,
	people: (query: string) => ['people', query] as const,
};

/** Who is signed in, as far as the app is concerned. */
export type Session =
	| { state: 'signedOut' }
	| { state: 'noProfile' }
	| { state: 'ready'; profile: Profile };

/**
 * The signed-in user. GET profile answers 401 when signed out and 404 when signed in without a profile,
 * which is the state between registering and picking a username.
 */
export function useSession() {
	return useQuery({
		queryKey: keys.me,
		queryFn: async (): Promise<Session> => {
			try {
				const profile = await unwrap(api.GET('/api/v1/profiles/me'));
				return { state: 'ready', profile };
			} catch (error) {
				if (error instanceof ApiError && error.status === 401) {
					return { state: 'signedOut' };
				}
				if (error instanceof ApiError && error.status === 404) {
					return { state: 'noProfile' };
				}
				throw error;
			}
		},
		staleTime: 5 * 60_000,
	});
}

export function useLogin() {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: async (input: { email: string; password: string; remember: boolean }) => {
			const { response } = await api.POST('/api/v1/auth/login', {
				params: { query: input.remember ? { useCookies: true } : { useSessionCookies: true } },
				body: { email: input.email, password: input.password },
			});
			if (response.status === 401) {
				throw new ApiError(401, { detail: 'The email or password is wrong.' });
			}
			if (!response.ok) {
				throw new ApiError(response.status, undefined);
			}
		},
		onSuccess: () => queryClient.invalidateQueries({ queryKey: keys.me }),
	});
}

export function useRegister() {
	return useMutation({
		mutationFn: (input: { email: string; password: string }) =>
			unwrap(api.POST('/api/v1/auth/register', { body: input })),
	});
}

export function useLogout() {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: () => unwrap(api.POST('/api/v1/auth/logout')),
		onSuccess: () => {
			queryClient.setQueryData<Session>(keys.me, { state: 'signedOut' });
			queryClient.removeQueries({ predicate: (query) => query.queryKey[0] !== 'me' });
		},
	});
}

export function useDeleteAccount() {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: (password: string) => unwrap(api.DELETE('/api/v1/account', { body: { password } })),
		onSuccess: () => {
			queryClient.setQueryData<Session>(keys.me, { state: 'signedOut' });
			queryClient.removeQueries({ predicate: (query) => query.queryKey[0] !== 'me' });
		},
	});
}

/** A public profile; null when no profile has the username. */
export function useProfile(username: string) {
	return useQuery({
		queryKey: keys.profile(username),
		queryFn: async () => {
			try {
				return await unwrap(api.GET('/api/v1/profiles/{username}', { params: { path: { username } } }));
			} catch (error) {
				if (error instanceof ApiError && (error.status === 404 || error.status === 400)) {
					return null;
				}
				throw error;
			}
		},
	});
}

/** Whether a username is free: true, false, or undefined while unknown. */

export async function isUsernameFree(username: string): Promise<boolean | undefined> {
	const { response } = await api.GET('/api/v1/profiles/{username}', { params: { path: { username } } });
	return response.status === 404 ? true : response.status === 200 ? false : undefined;
}

export function useSaveProfile() {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: (request: SaveProfileRequest) => unwrap(api.PUT('/api/v1/profiles/me', { body: request })),
		onSuccess: (profile) => {
			queryClient.setQueryData<Session>(keys.me, { state: 'ready', profile });
			queryClient.setQueryData(keys.profile(profile.username), profile);
			void queryClient.invalidateQueries({ queryKey: ['profile'] });
			void queryClient.invalidateQueries({ queryKey: ['people'] });
		},
	});
}

export function useSetAvatar() {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: (file: File) =>
			unwrap(
				api.PUT('/api/v1/profiles/me/avatar', {
					body: { file } as never,
					bodySerializer: () => {
						const form = new FormData();
						form.append('file', file);
						return form;
					},
				}),
			),
		onSuccess: (profile) => {
			queryClient.setQueryData<Session>(keys.me, { state: 'ready', profile });
			queryClient.setQueryData(keys.profile(profile.username), profile);
		},
	});
}

export function useRemoveAvatar() {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: () => unwrap(api.DELETE('/api/v1/profiles/me/avatar')),
		onSuccess: () => {
			void queryClient.invalidateQueries({ queryKey: keys.me });
			void queryClient.invalidateQueries({ queryKey: ['profile'] });
		},
	});
}

/** Profiles whose username or display name contains the query. */
export function usePeopleSearch(query: string, pageSize = 20) {
	const trimmed = query.trim();
	return useQuery({
		queryKey: [...keys.people(trimmed), pageSize],
		queryFn: () => unwrap(api.GET('/api/v1/profiles', { params: { query: { Query: trimmed, PageSize: pageSize } } })),
		enabled: trimmed.length > 0,
		placeholderData: keepPreviousData,
	});
}

const shelfPageSize = 48;

async function fetchShelfPage(username: string, kind: MediaKind, status: ProgressStatus | null, page: number) {
	const query = { Page: page, PageSize: shelfPageSize, ...(status ? { Status: status } : {}) };
	if (kind === 'books') {
		return unwrap(api.GET('/api/v1/profiles/{username}/books', { params: { path: { username }, query } }));
	}
	return unwrap(api.GET('/api/v1/profiles/{username}/videos', { params: { path: { username }, query } }));
}

/**
 * One shelf of a profile, page by page ("Load more"). The owner's private notes are not in these lists;
 * the item dialog fetches the full entry for the owner.
 */
export function useShelf(username: string, kind: MediaKind, status: ProgressStatus | null) {
	return useInfiniteQuery({
		queryKey: [...keys.shelf(username, kind), status ?? 'all'],
		queryFn: ({ pageParam }) => fetchShelfPage(username, kind, status, pageParam),
		initialPageParam: 1,
		getNextPageParam: (last) => (last.page * last.pageSize < last.totalCount ? last.page + 1 : undefined),
	});
}

/** Just the total count of a shelf, for the tab badges. */
export function useShelfCount(username: string, kind: MediaKind) {
	return useQuery({
		queryKey: [...keys.shelf(username, kind), 'count'],
		queryFn: async () => {
			const query = { Page: 1, PageSize: 1 };
			const page =
				kind === 'books'
					? await unwrap(api.GET('/api/v1/profiles/{username}/books', { params: { path: { username }, query } }))
					: await unwrap(api.GET('/api/v1/profiles/{username}/videos', { params: { path: { username }, query } }));
			return page.totalCount;
		},
	});
}

/** The owner's own entry, notes included. */
export function useOwnShelfItem(kind: MediaKind, id: string | undefined, enabled: boolean) {
	return useQuery({
		queryKey: ['ownItem', kind, id],
		queryFn: async (): Promise<ShelfItem> =>
			kind === 'books'
				? await unwrap(api.GET('/api/v1/profiles/me/books/{id}', { params: { path: { id: id! } } }))
				: await unwrap(api.GET('/api/v1/profiles/me/videos/{id}', { params: { path: { id: id! } } })),
		enabled: enabled && id !== undefined,
	});
}

export function useUpdateShelfItem(kind: MediaKind) {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: async ({ id, request }: { id: string; request: UpdateShelfItemRequest }): Promise<ShelfItem> =>
			kind === 'books'
				? await unwrap(api.PUT('/api/v1/profiles/me/books/{id}', { params: { path: { id } }, body: request }))
				: await unwrap(api.PUT('/api/v1/profiles/me/videos/{id}', { params: { path: { id } }, body: request })),
		onSuccess: (item) => {
			queryClient.setQueryData(['ownItem', kind, item.id], item);
			void queryClient.invalidateQueries({ queryKey: keys.shelfAll });
		},
	});
}

export function useRemoveShelfItem(kind: MediaKind) {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: async (id: string) => {
			if (kind === 'books') {
				await unwrap(api.DELETE('/api/v1/profiles/me/books/{id}', { params: { path: { id } } }));
			} else {
				await unwrap(api.DELETE('/api/v1/profiles/me/videos/{id}', { params: { path: { id } } }));
			}
		},
		onSuccess: () => queryClient.invalidateQueries({ queryKey: keys.shelfAll }),
	});
}

export interface AddEntry {
	status: ProgressStatus;
	format: ShelfItem['format'];
	rating: number | null;
}

export function useAddShelfItem(kind: MediaKind) {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: async ({ catalogueId, entry }: { catalogueId: string; entry: AddEntry }): Promise<ShelfItem> => {
			if (kind === 'books') {
				return unwrap(api.POST('/api/v1/profiles/me/books', { body: { bookId: catalogueId, ...entry } })) as Promise<ShelfBook>;
			}
			return unwrap(api.POST('/api/v1/profiles/me/videos', { body: { videoId: catalogueId, ...entry } })) as Promise<ShelfVideo>;
		},
		onSuccess: () => queryClient.invalidateQueries({ queryKey: keys.shelfAll }),
	});
}

export type BookSearchField = 'Title' | 'Author' | 'Isbn';

export function useBookSearch(field: BookSearchField, text: string) {
	const trimmed = text.trim();
	return useQuery({
		queryKey: ['bookSearch', field, trimmed],
		queryFn: () => unwrap(api.GET('/api/v1/books', { params: { query: { [field]: trimmed } } })),
		enabled: trimmed.length > 1,
	});
}

export function useVideoSearch(title: string, type: VideoType | null, year: number | null) {
	const trimmed = title.trim();
	return useInfiniteQuery({
		queryKey: ['videoSearch', trimmed, type, year],
		queryFn: ({ pageParam }) =>
			unwrap(
				api.GET('/api/v1/videos', {
					params: { query: { Title: trimmed, Page: pageParam, ...(type ? { Type: type } : {}), ...(year ? { Year: year } : {}) } },
				}),
			),
		initialPageParam: 1,
		// OMDb pages hold 10 results; a short page is the last one.
		getNextPageParam: (last, pages) => (last.length >= 10 && pages.length < 10 ? pages.length + 1 : undefined),
		enabled: trimmed.length > 1,
	});
}
