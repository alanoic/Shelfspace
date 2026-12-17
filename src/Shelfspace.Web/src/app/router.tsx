import { createBrowserRouter } from 'react-router';
import { AppLayout } from '../components/AppLayout';
import { AccountPage } from '../pages/AccountPage';
import { EditProfilePage } from '../pages/EditProfilePage';
import { LoginPage } from '../pages/LoginPage';
import { NotFoundPage } from '../pages/NotFoundPage';
import { PeoplePage } from '../pages/PeoplePage';
import { ProfilePage } from '../pages/ProfilePage';
import { RegisterPage } from '../pages/RegisterPage';
import { StartPage } from '../pages/StartPage';
import { WelcomePage } from '../pages/WelcomePage';
import { FinishSignUp, RequireNoProfile, RequireProfile, RequireSignedOut } from './guards';

export const router = createBrowserRouter([
	{
		element: <AppLayout />,
		children: [
			{ path: '/', element: <FinishSignUp><StartPage /></FinishSignUp> },
			{ path: '/login', element: <RequireSignedOut><LoginPage /></RequireSignedOut> },
			{ path: '/register', element: <RequireSignedOut><RegisterPage /></RequireSignedOut> },
			{ path: '/welcome', element: <RequireNoProfile><WelcomePage /></RequireNoProfile> },
			{ path: '/people', element: <FinishSignUp><PeoplePage /></FinishSignUp> },
			{ path: '/u/:username/:media?/:itemId?', element: <FinishSignUp><ProfilePage /></FinishSignUp> },
			{ path: '/settings/profile', element: <RequireProfile><EditProfilePage /></RequireProfile> },
			{ path: '/settings/account', element: <RequireProfile><AccountPage /></RequireProfile> },
			{ path: '*', element: <NotFoundPage /> },
		],
	},
]);
