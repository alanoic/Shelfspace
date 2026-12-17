import { Button, Container } from '@mantine/core';
import { IconBooksOff } from '@tabler/icons-react';
import { Link } from 'react-router';
import { EmptyState } from '../components/EmptyState';

export function NotFoundPage({ title = 'This page is not on any shelf', text = 'The link may be old, or the address mistyped.' }: { title?: string; text?: string }) {
	return (
		<Container size="sm" py="xl">
			<EmptyState
				icon={IconBooksOff}
				title={title}
				text={text}
				action={
					<Button component={Link} to="/" variant="default" mt="sm">
						Go to the start page
					</Button>
				}
			/>
		</Container>
	);
}
