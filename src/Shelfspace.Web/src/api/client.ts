import createClient from 'openapi-fetch';
import type { paths } from './schema';

/**
 * The typed API client. The app is served from the same origin as the API (Vite and YARP proxy /api),
 * so the Identity cookie goes along without any CORS setup.
 */
export const api = createClient<paths>({ baseUrl: '', credentials: 'same-origin' });

/** RFC 7807 problem details, with ASP.NET Core's field errors when it is a validation problem. */
export interface Problem {
	title?: string | null;
	detail?: string | null;
	status?: number | null;
	errors?: Record<string, string[]>;
}

/** A failed API call: the HTTP status plus the problem details the server sent, if any. */
export class ApiError extends Error {
	readonly status: number;
	readonly problem: Problem | undefined;

	constructor(status: number, problem: Problem | undefined) {
		super(describeProblem(status, problem));
		this.name = 'ApiError';
		this.status = status;
		this.problem = problem;
	}

	/** The field errors, keyed as the server named them (camelCase for DTO properties). */
	get fieldErrors(): Record<string, string[]> {
		return this.problem?.errors ?? {};
	}
}

function describeProblem(status: number, problem: Problem | undefined): string {
	const fieldErrors = Object.values(problem?.errors ?? {}).flat();
	if (fieldErrors.length > 0) {
		return fieldErrors.join(' ');
	}
	return problem?.detail ?? problem?.title ?? `The server answered ${status}.`;
}

/**
 * Unwraps an openapi-fetch result: returns the data, or throws an {@link ApiError}.
 */
export async function unwrap<T>(call: Promise<{ data?: T; error?: unknown; response: Response }>): Promise<T> {
	const { data, error, response } = await call;
	if (!response.ok) {
		throw new ApiError(response.status, typeof error === 'object' && error !== null ? (error as Problem) : undefined);
	}
	return data as T;
}

/** The message to show for any error thrown by a query or mutation. */
export function errorMessage(error: unknown): string {
	if (error instanceof Error) {
		return error.message;
	}
	return 'Something went wrong.';
}
