/** The parts of a profile that name it. */
interface Named {
	username: string;
	displayName?: string | null;
}

/**
 * The display name to show next to the username, or null when there is none worth showing: it is blank, or it is
 * just the username again. Use the username alone then, so it isn't shown twice.
 */
export function displayNameOf({ username, displayName }: Named): string | null {
	const name = displayName?.trim();
	return name && name.toLowerCase() !== username.toLowerCase() ? name : null;
}
