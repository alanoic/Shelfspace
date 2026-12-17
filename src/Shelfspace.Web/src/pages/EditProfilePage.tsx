import {
	ActionIcon,
	Affix,
	Alert,
	Button,
	Container,
	Group,
	Paper,
	Select,
	Stack,
	Text,
	Textarea,
	TextInput,
	Title,
	Transition,
} from '@mantine/core';
import { Dropzone, IMAGE_MIME_TYPE } from '@mantine/dropzone';
import { useForm } from '@mantine/form';
import { notifications } from '@mantine/notifications';
import { IconArrowDown, IconArrowUp, IconAt, IconLock, IconPhotoUp, IconPlus, IconTrash } from '@tabler/icons-react';
import { useEffect, useState } from 'react';
import { Link, useBlocker } from 'react-router';
import { ApiError, errorMessage } from '../api/client';
import { useRemoveAvatar, useSaveProfile, useSession, useSetAvatar } from '../api/queries';
import type { LinkPlatform, Profile } from '../api/types';
import { UserAvatar } from '../components/UserAvatar';
import { platformOrder, platforms } from '../platforms';

const maxLinks = 10;
const maxAvatarBytes = 2 * 1024 * 1024;

export function EditProfilePage() {
	const { data: session } = useSession();
	// RequireProfile guarantees a profile here.
	const profile = session?.state === 'ready' ? session.profile : null;
	if (!profile) {
		return null;
	}
	return (
		<Container size="sm" py="xl">
			<Stack gap="xl">
				<Group justify="space-between">
					<Title order={2}>Edit profile</Title>
					<Button component={Link} to={`/u/${encodeURIComponent(profile.username)}`} variant="subtle">
						View my shelf
					</Button>
				</Group>
				<AvatarSection profile={profile} />
				<ProfileForm profile={profile} />
			</Stack>
		</Container>
	);
}

function AvatarSection({ profile }: { profile: Profile }) {
	const setAvatar = useSetAvatar();
	const removeAvatar = useRemoveAvatar();
	const [problem, setProblem] = useState<string | null>(null);

	const upload = (file: File) => {
		setProblem(null);
		setAvatar.mutate(file, {
			onSuccess: () => notifications.show({ color: 'teal', message: 'Picture updated' }),
			onError: (error) => setProblem(errorMessage(error)),
		});
	};

	return (
		<Paper p="lg">
			<Text fw={600} mb="sm">
				Profile picture
			</Text>
			<Group align="center" gap="lg" wrap="nowrap">
				<UserAvatar username={profile.username} displayName={profile.displayName} avatarUrl={profile.avatarUrl} size={96} radius={96} />
				<Stack gap="xs" flex={1}>
					<Dropzone
						onDrop={(files) => files[0] && upload(files[0])}
						onReject={() => setProblem('Use a PNG, JPEG or WebP image of at most 2 MB.')}
						maxSize={maxAvatarBytes}
						maxFiles={1}
						multiple={false}
						accept={IMAGE_MIME_TYPE.filter((type) => ['image/png', 'image/jpeg', 'image/webp'].includes(type))}
						loading={setAvatar.isPending}
						p="md"
					>
						<Group gap="sm" justify="center" style={{ pointerEvents: 'none' }}>
							<IconPhotoUp size={24} stroke={1.5} />
							<div>
								<Text fz="sm">Drop an image here or click to choose one</Text>
								<Text fz="xs" c="dimmed">
									PNG, JPEG or WebP, at most 2 MB. Square works best.
								</Text>
							</div>
						</Group>
					</Dropzone>
					{profile.avatarUrl && (
						<Group>
							<Button
								size="xs"
								variant="subtle"
								color="red"
								leftSection={<IconTrash size={14} />}
								loading={removeAvatar.isPending}
								onClick={() => removeAvatar.mutate(undefined, { onError: (error) => setProblem(errorMessage(error)) })}
							>
								Remove picture
							</Button>
						</Group>
					)}
					{problem && (
						<Text fz="sm" c="red">
							{problem}
						</Text>
					)}
				</Stack>
			</Group>
		</Paper>
	);
}

interface LinkRow {
	platform: LinkPlatform | null;
	handle: string;
}

interface FormValues {
	displayName: string;
	bio: string;
	links: LinkRow[];
}

function valuesOf(profile: Profile): FormValues {
	return {
		displayName: profile.displayName ?? '',
		bio: profile.bio ?? '',
		links: profile.links.map((link) => ({ platform: link.platform, handle: link.handle })),
	};
}

function ProfileForm({ profile }: { profile: Profile }) {
	const save = useSaveProfile();
	const form = useForm<FormValues>({
		initialValues: valuesOf(profile),
		validate: {
			links: {
				platform: (value) => (value ? null : 'Pick a site'),
				handle: (value) => (value.trim() ? null : 'Enter your name there'),
			},
		},
	});
	const values = form.getValues();
	const dirty = form.isDirty();

	// Warn before leaving with unsaved changes.
	const blocker = useBlocker(({ currentLocation, nextLocation }) => dirty && !save.isPending && currentLocation.pathname !== nextLocation.pathname);
	useEffect(() => {
		if (blocker.state === 'blocked') {
			if (window.confirm('Leave without saving your changes?')) {
				blocker.proceed();
			} else {
				blocker.reset();
			}
		}
	}, [blocker]);

	const usedPlatforms = new Set(values.links.map((link) => link.platform));

	const submit = form.onSubmit((submitted) =>
		save.mutate(
			{
				displayName: submitted.displayName.trim() || null,
				bio: submitted.bio.trim() || null,
				links: submitted.links.map((link) => ({ platform: link.platform!, handle: link.handle.trim() })),
			},
			{
				onSuccess: (saved) => {
					form.setInitialValues(valuesOf(saved));
					form.setValues(valuesOf(saved));
					notifications.show({ color: 'teal', message: 'Profile saved' });
				},
			},
		),
	);

	const serverErrors = save.error instanceof ApiError && save.error.status === 400 ? save.error.message : null;

	return (
		<form onSubmit={submit} noValidate>
			<Stack gap="xl" pb={80}>
				<Paper p="lg">
					<Stack>
						<TextInput
							label="Username"
							value={profile.username}
							readOnly
							variant="filled"
							leftSection={<IconAt size={16} />}
							rightSection={<IconLock size={16} />}
							description={`Your shelf is at /u/${profile.username}. Usernames can't be changed.`}
						/>
						<TextInput label="Display name" maxLength={100} {...form.getInputProps('displayName')} />
						<Textarea
							label="Bio"
							autosize
							minRows={3}
							maxRows={10}
							maxLength={1000}
							description={`${values.bio.length}/1000`}
							{...form.getInputProps('bio')}
						/>
					</Stack>
				</Paper>

				<Paper p="lg">
					<Stack gap="sm">
						<div>
							<Text fw={600}>Links</Text>
							<Text fz="sm" c="dimmed">
								Your accounts on other sites, in the order they show on your shelf. A pasted profile URL works too.
							</Text>
						</div>
						{values.links.map((link, index) => {
							const info = link.platform ? platforms[link.platform] : null;
							const Icon = info?.icon;
							return (
								<Group key={form.key(`links.${index}`)} align="flex-start" gap="xs" wrap="nowrap">
									<Select
										w={170}
										placeholder="Site"
										aria-label="Site"
										data={platformOrder.map((platform) => ({
											value: platform,
											label: platforms[platform].label,
											disabled: platform !== link.platform && usedPlatforms.has(platform),
										}))}
										leftSection={Icon ? <Icon size={16} /> : undefined}
										allowDeselect={false}
										searchable
										{...form.getInputProps(`links.${index}.platform`)}
									/>
									<TextInput
										flex={1}
										placeholder={info?.placeholder ?? 'Your name there'}
										aria-label={info ? `${info.label} name` : 'Name'}
										{...form.getInputProps(`links.${index}.handle`)}
									/>
									<ActionIcon.Group>
										<ActionIcon variant="default" size="lg" aria-label="Move up" disabled={index === 0} onClick={() => form.reorderListItem('links', { from: index, to: index - 1 })}>
											<IconArrowUp size={16} />
										</ActionIcon>
										<ActionIcon
											variant="default"
											size="lg"
											aria-label="Move down"
											disabled={index === values.links.length - 1}
											onClick={() => form.reorderListItem('links', { from: index, to: index + 1 })}
										>
											<IconArrowDown size={16} />
										</ActionIcon>
										<ActionIcon variant="default" size="lg" aria-label="Remove link" onClick={() => form.removeListItem('links', index)}>
											<IconTrash size={16} />
										</ActionIcon>
									</ActionIcon.Group>
								</Group>
							);
						})}
						<Group>
							<Button
								variant="default"
								leftSection={<IconPlus size={16} />}
								disabled={values.links.length >= maxLinks}
								onClick={() => form.insertListItem('links', { platform: null, handle: '' })}
							>
								Add link
							</Button>
							{values.links.length >= maxLinks && (
								<Text fz="sm" c="dimmed">
									Up to {maxLinks} links.
								</Text>
							)}
						</Group>
					</Stack>
				</Paper>

				{save.isError && !(save.error instanceof ApiError && save.error.status === 409) && (
					<Alert color="red" variant="light">
						{serverErrors ?? errorMessage(save.error)}
					</Alert>
				)}
			</Stack>

			<Affix position={{ bottom: 20, left: 0, right: 0 }}>
				<Transition mounted={dirty} transition="slide-up">
					{(styles) => (
						<Container size="sm" style={styles}>
							<Paper p="sm" shadow="lg" radius="lg">
								<Group justify="space-between">
									<Text fz="sm">You have unsaved changes.</Text>
									<Group gap="xs">
										<Button variant="default" onClick={() => form.reset()}>
											Discard
										</Button>
										<Button onClick={() => submit()} loading={save.isPending}>
											Save profile
										</Button>
									</Group>
								</Group>
							</Paper>
						</Container>
					)}
				</Transition>
			</Affix>
		</form>
	);
}
