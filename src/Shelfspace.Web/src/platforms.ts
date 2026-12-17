import {
	IconBook,
	IconBrandBluesky,
	IconBrandDiscord,
	IconBrandGithub,
	IconBrandInstagram,
	IconBrandLetterboxd,
	IconBrandMastodon,
	IconBrandReddit,
	IconBrandSteam,
	IconBrandTiktok,
	IconBrandTwitch,
	IconBrandX,
	IconBrandYoutube,
	IconDeviceTv,
	IconMovie,
	IconWorld,
	type Icon,
} from '@tabler/icons-react';
import type { LinkPlatform } from './api/types';

export interface PlatformInfo {
	label: string;
	icon: Icon;
	/** What to type in the handle field. */
	placeholder: string;
}

/** Display details of each profile link platform; the server owns the handle rules and URLs. */
export const platforms: Record<LinkPlatform, PlatformInfo> = {
	Website: { label: 'Website', icon: IconWorld, placeholder: 'https://example.com' },
	Instagram: { label: 'Instagram', icon: IconBrandInstagram, placeholder: 'username' },
	Twitch: { label: 'Twitch', icon: IconBrandTwitch, placeholder: 'username' },
	Reddit: { label: 'Reddit', icon: IconBrandReddit, placeholder: 'username, without u/' },
	YouTube: { label: 'YouTube', icon: IconBrandYoutube, placeholder: 'handle, without the @' },
	TikTok: { label: 'TikTok', icon: IconBrandTiktok, placeholder: 'username, without the @' },
	X: { label: 'X', icon: IconBrandX, placeholder: 'username, without the @' },
	Bluesky: { label: 'Bluesky', icon: IconBrandBluesky, placeholder: 'name.bsky.social' },
	Mastodon: { label: 'Mastodon', icon: IconBrandMastodon, placeholder: 'user@server' },
	GitHub: { label: 'GitHub', icon: IconBrandGithub, placeholder: 'username' },
	Discord: { label: 'Discord', icon: IconBrandDiscord, placeholder: 'username' },
	Steam: { label: 'Steam', icon: IconBrandSteam, placeholder: 'custom id or SteamID64' },
	Goodreads: { label: 'Goodreads', icon: IconBook, placeholder: 'user id, such as 12345678' },
	StoryGraph: { label: 'The StoryGraph', icon: IconBook, placeholder: 'username' },
	Letterboxd: { label: 'Letterboxd', icon: IconBrandLetterboxd, placeholder: 'username' },
	Trakt: { label: 'Trakt', icon: IconDeviceTv, placeholder: 'username' },
	Imdb: { label: 'IMDb', icon: IconMovie, placeholder: 'user id, such as ur12345678' },
};

export const platformOrder = Object.keys(platforms) as LinkPlatform[];
