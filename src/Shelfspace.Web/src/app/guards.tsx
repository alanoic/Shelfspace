import { Center, Loader } from '@mantine/core';
import type { ReactNode } from 'react';
import { Navigate, useLocation } from 'react-router';
import { useSession } from '../api/queries';

function Loading() {
	return (
		<Center mih="50vh">
			<Loader />
		</Center>
	);
}

/** Only signed-in users with a profile. Visitors go to sign in, users without a profile to the username step. */
export function RequireProfile({ children }: { children: ReactNode }) {
	const { data: session, isPending } = useSession();
	const location = useLocation();
	if (isPending) {
		return <Loading />;
	}
	if (!session || session.state === 'signedOut') {
		return <Navigate to={`/login?next=${encodeURIComponent(location.pathname)}`} replace />;
	}
	if (session.state === 'noProfile') {
		return <Navigate to="/welcome" replace />;
	}
	return children;
}

/** The username step: only for signed-in users who have no profile yet. */
export function RequireNoProfile({ children }: { children: ReactNode }) {
	const { data: session, isPending } = useSession();
	if (isPending) {
		return <Loading />;
	}
	if (!session || session.state === 'signedOut') {
		return <Navigate to="/login" replace />;
	}
	if (session.state === 'ready') {
		return <Navigate to={`/u/${encodeURIComponent(session.profile.username)}`} replace />;
	}
	return children;
}

/** Sign-in and register pages: signed-in users skip them. */
export function RequireSignedOut({ children }: { children: ReactNode }) {
	const { data: session, isPending } = useSession();
	if (isPending) {
		return <Loading />;
	}
	if (session?.state === 'noProfile') {
		return <Navigate to="/welcome" replace />;
	}
	if (session?.state === 'ready') {
		return <Navigate to={`/u/${encodeURIComponent(session.profile.username)}`} replace />;
	}
	return children;
}

/**
 * Pages anyone may see. A signed-in user who has not picked a username yet is sent to that step first,
 * so a half-finished sign-up can't get lost.
 */
export function FinishSignUp({ children }: { children: ReactNode }) {
	const { data: session } = useSession();
	if (session?.state === 'noProfile') {
		return <Navigate to="/welcome" replace />;
	}
	return children;
}
