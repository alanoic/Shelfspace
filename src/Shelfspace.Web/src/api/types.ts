import type { components } from './schema';

type Schemas = components['schemas'];

export type Profile = Schemas['ProfileDto'];
export type ProfileLink = Schemas['ProfileLinkDto'];
export type ProfileSummary = Schemas['ProfileSummaryDto'];
export type LinkPlatform = Schemas['LinkPlatform'];
export type SaveProfileRequest = Schemas['SaveProfileRequest'];
export type Book = Schemas['BookDto'];
export type Video = Schemas['VideoDto'];
export type VideoSummary = Schemas['VideoSummaryDto'];
export type VideoType = Schemas['VideoType'];
export type ShelfBook = Schemas['ShelfBookDto'];
export type ShelfVideo = Schemas['ShelfVideoDto'];
export type ShelfItem = ShelfBook | ShelfVideo;
export type ProgressStatus = Schemas['ProgressStatus'];
export type CopyFormat = Schemas['CopyFormat'];
export type UpdateShelfItemRequest = Schemas['UpdateShelfItemRequest'];

export const progressStatuses: readonly ProgressStatus[] = ['NotStarted', 'InProgress', 'OnHold', 'Finished', 'Abandoned'];
export const copyFormats: readonly CopyFormat[] = ['Physical', 'Digital'];
