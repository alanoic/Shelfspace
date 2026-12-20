export interface paths {
	"/api/v1/auth/register": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["RegisterRequest"];
				};
			};
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content?: never;
				};
				/** @description Bad Request */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/problem+json": components["schemas"]["HttpValidationProblemDetails"];
					};
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/login": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		post: {
			parameters: {
				query?: {
					useCookies?: boolean;
					useSessionCookies?: boolean;
				};
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["LoginRequest"];
				};
			};
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["AccessTokenResponse"];
					};
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/refresh": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["RefreshRequest"];
				};
			};
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["AccessTokenResponse"];
					};
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/confirmEmail": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get: operations["MapIdentityApi-/api/v1/auth/confirmEmail"];
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/resendConfirmationEmail": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["ResendConfirmationEmailRequest"];
				};
			};
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content?: never;
				};
				/** @description Bad Request */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/problem+json": components["schemas"]["HttpValidationProblemDetails"];
					};
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/forgotPassword": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["ForgotPasswordRequest"];
				};
			};
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content?: never;
				};
				/** @description Bad Request */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/problem+json": components["schemas"]["HttpValidationProblemDetails"];
					};
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/resetPassword": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["ResetPasswordRequest"];
				};
			};
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content?: never;
				};
				/** @description Bad Request */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/problem+json": components["schemas"]["HttpValidationProblemDetails"];
					};
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/manage/2fa": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["TwoFactorRequest"];
				};
			};
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["TwoFactorResponse"];
					};
				};
				/** @description Bad Request */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/problem+json": components["schemas"]["HttpValidationProblemDetails"];
					};
				};
				/** @description Not Found */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content?: never;
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/manage/info": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["InfoResponse"];
					};
				};
				/** @description Bad Request */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/problem+json": components["schemas"]["HttpValidationProblemDetails"];
					};
				};
				/** @description Not Found */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content?: never;
				};
			};
		};
		put?: never;
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["InfoRequest"];
				};
			};
			responses: {
				/** @description OK */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["InfoResponse"];
					};
				};
				/** @description Bad Request */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/problem+json": components["schemas"]["HttpValidationProblemDetails"];
					};
				};
				/** @description Not Found */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content?: never;
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/auth/logout": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		/**
		 * Signs out the caller by clearing the sign-in cookie.
		 * @description Always answers 204, also when the caller was not signed in.
		 */
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description No Content */
				204: {
					headers: {
						[name: string]: unknown;
					};
					content?: never;
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/account": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		put?: never;
		post?: never;
		/**
		 * Deletes the signed-in user's account, with their profile, profile image and shelves.
		 * @description Cannot be undone. Books and videos stay in the shared catalogue for other users.
		 */
		delete: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["DeleteAccountRequest"];
					"text/json": components["schemas"]["DeleteAccountRequest"];
					"application/*+json": components["schemas"]["DeleteAccountRequest"];
				};
			};
			responses: {
				/** @description The account was deleted. */
				204: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": unknown;
					};
				};
				/** @description The password is missing or wrong. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The account no longer exists. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/books": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/**
		 * Searches for books by author, title and/or ISBN.
		 * @description At least one parameter must be given. Books must match every parameter given.
		 */
		get: {
			parameters: {
				query?: {
					/** @description Author name to search for. */
					Author?: string;
					/** @description Book title to search for. */
					Title?: string;
					/** @description ISBN-10 or ISBN-13 to search for. */
					Isbn?: string;
				};
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The matching books; empty when none matched. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["BookDto"][];
					};
				};
				/** @description No search parameter was given, or one is too long. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The book source could not be reached. */
				502: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/books/{id}": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Gets the details of a book by its identifier at the book source. */
		get: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The book's id from a search result: a Google Books volume id, or an Open Library edition key such as OL7353617M. */
					id: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The book. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["BookDto"];
					};
				};
				/** @description The identifier is malformed. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description No book has that identifier. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The book source could not be reached. */
				502: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/me/books": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Lists the signed-in user's books, newest first. */
		get: {
			parameters: {
				query?: {
					/** @description Only items with this status, when given. */
					Status?: components["schemas"]["ProgressStatus"];
					/** @description The page to return, starting at 1. */
					Page?: number;
					/** @description The most items on a page, from 1 to 100. */
					PageSize?: number;
				};
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description One page of the books, with the total count; the page is empty when there are none. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfPageOfShelfBookDto"];
					};
				};
				/** @description A parameter is out of range. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		/**
		 * Adds a book to the signed-in user's shelf.
		 * @description Pass the id of a book search result. The same edition (matched by ISBN) can be on a shelf only once.
		 */
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["AddShelfBookRequest"];
					"text/json": components["schemas"]["AddShelfBookRequest"];
					"application/*+json": components["schemas"]["AddShelfBookRequest"];
				};
			};
			responses: {
				/** @description The new shelf item. */
				201: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfBookDto"];
					};
				};
				/** @description A field is missing or invalid. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The book source has no book with that id. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The book is already on the user's shelf. */
				409: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The book source could not be reached. */
				502: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/me/books/{id}": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Gets one of the signed-in user's books. */
		get: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The shelf item's id. */
					id: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The book. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfBookDto"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has no shelf item with that id. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		/** Replaces the signed-in user's fields on one of their books. */
		put: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The shelf item's id. */
					id: string;
				};
				cookie?: never;
			};
			/** @description Cancels the request. */
			requestBody: {
				content: {
					"application/json": components["schemas"]["UpdateShelfItemRequest"];
					"text/json": components["schemas"]["UpdateShelfItemRequest"];
					"application/*+json": components["schemas"]["UpdateShelfItemRequest"];
				};
			};
			responses: {
				/** @description The changed shelf item. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfBookDto"];
					};
				};
				/** @description A field is invalid. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has no shelf item with that id. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		post?: never;
		/** Removes a book from the signed-in user's shelf. */
		delete: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The shelf item's id. */
					id: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The book was removed. */
				204: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": unknown;
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has no shelf item with that id. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/{username}/books": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Lists the books on a profile, newest first. Private notes are left out. */
		get: {
			parameters: {
				query?: {
					/** @description Only items with this status, when given. */
					Status?: components["schemas"]["ProgressStatus"];
					/** @description The page to return, starting at 1. */
					Page?: number;
					/** @description The most items on a page, from 1 to 100. */
					PageSize?: number;
				};
				header?: never;
				path: {
					/** @description The profile's username. */
					username: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description One page of the books, with the total count; the page is empty when there are none. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfPageOfShelfBookDto"];
					};
				};
				/** @description The username or a parameter is invalid. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description No profile has that username. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/**
		 * Finds profiles whose username or display name contains the query, ignoring case.
		 * @description An exact username comes first, then usernames that start with the query, then the rest by username.
		 */
		get: {
			parameters: {
				query?: {
					/** @description Text to find in the username or display name, ignoring case. */
					Query?: string;
					/** @description The page to return, starting at 1. */
					Page?: number;
					/** @description The most profiles on a page, from 1 to 50. */
					PageSize?: number;
				};
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description One page of matching profiles, with the total count; the page is empty when nothing matches. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProfilePage"];
					};
				};
				/** @description The query is missing or too long, or a parameter is out of range. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/me": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Gets the signed-in user's profile. */
		get: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The profile. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProfileDto"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has not created a profile yet; create it with PUT. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		/**
		 * Creates the signed-in user's profile, or replaces its fields.
		 * @description Every field is replaced, links included. The username is required when the profile is created and can never
		 *     change: later saves leave it out or send the current one. The profile image is set separately with
		 *     PUT /api/v1/profiles/me/avatar.
		 */
		put: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["SaveProfileRequest"];
					"text/json": components["schemas"]["SaveProfileRequest"];
					"application/*+json": components["schemas"]["SaveProfileRequest"];
				};
			};
			responses: {
				/** @description The saved profile. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProfileDto"];
					};
				};
				/** @description A field is missing or invalid, or a new profile has no username. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description Another profile has that username, or the request tries to change the username. */
				409: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/me/avatar": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		get?: never;
		/**
		 * Replaces the signed-in user's profile image.
		 * @description Send the image as the multipart form field "file": a PNG, JPEG or WebP image of at most 2 MB (Images:MaxBytes).
		 */
		put: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"multipart/form-data": {
						file?: components["schemas"]["IFormFile"];
					};
				};
			};
			responses: {
				/** @description The profile with its new image URL. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProfileDto"];
					};
				};
				/** @description No file was sent, or it is too large or not a PNG, JPEG or WebP image. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has not created a profile yet. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		post?: never;
		/** Removes the signed-in user's profile image. */
		delete: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The image was removed, or there was none. */
				204: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": unknown;
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has not created a profile yet. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/{username}": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Gets a profile by username, ignoring case. */
		get: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The profile's username. */
					username: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The profile. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProfileDto"];
					};
				};
				/** @description The username is malformed. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description No profile has that username. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/{username}/avatar": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/**
		 * Gets a profile's image.
		 * @description Use the avatarUrl of the profile, which changes whenever the image does.
		 */
		get: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The profile's username. */
					username: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The PNG, JPEG or WebP image. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"image/png": components["schemas"]["FileStreamResult"];
						"image/jpeg": components["schemas"]["FileStreamResult"];
						"image/webp": components["schemas"]["FileStreamResult"];
						"application/json": unknown;
					};
				};
				/** @description The username is malformed. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description No profile has that username, or it has no image. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/videos": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/**
		 * Searches for films and shows by title.
		 * @description Results hold the IMDb identifier, title, type, year and poster; get the details with GET /api/v1/videos/{imdbId}.
		 *         Use type to return only films (Movie) or only shows (Series).
		 */
		get: {
			parameters: {
				query?: {
					/** @description Title to search for. Required. */
					Title?: string;
					/** @description Only return films (Movie) or only shows (Series). Both when not given. */
					Type?: components["schemas"]["VideoType"];
					/** @description Only return videos from this year. */
					Year?: number;
					/** @description The page of results, starting at 1. A page holds up to 10 videos. */
					Page?: number;
				};
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The matching films and shows; empty when none matched. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["VideoSummaryDto"][];
					};
				};
				/** @description No title was given, or a parameter is out of range. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The video source could not be reached. */
				502: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/videos/{imdbId}": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Gets the details of a film or show by its IMDb identifier. */
		get: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The IMDb identifier, such as tt0076759. */
					imdbId: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The film or show. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["VideoDto"];
					};
				};
				/** @description The identifier is not an IMDb title identifier. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description No film or show has that identifier. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The video source could not be reached. */
				502: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/me/videos": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Lists the signed-in user's films and shows, newest first. */
		get: {
			parameters: {
				query?: {
					/** @description Only items with this status, when given. */
					Status?: components["schemas"]["ProgressStatus"];
					/** @description The page to return, starting at 1. */
					Page?: number;
					/** @description The most items on a page, from 1 to 100. */
					PageSize?: number;
				};
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description One page of the films and shows, with the total count; the page is empty when there are none. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfPageOfShelfVideoDto"];
					};
				};
				/** @description A parameter is out of range. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		/**
		 * Adds a film or show to the signed-in user's shelf.
		 * @description Pass the IMDb id of a video search result. A title can be on a shelf only once.
		 */
		post: {
			parameters: {
				query?: never;
				header?: never;
				path?: never;
				cookie?: never;
			};
			requestBody: {
				content: {
					"application/json": components["schemas"]["AddShelfVideoRequest"];
					"text/json": components["schemas"]["AddShelfVideoRequest"];
					"application/*+json": components["schemas"]["AddShelfVideoRequest"];
				};
			};
			responses: {
				/** @description The new shelf item. */
				201: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfVideoDto"];
					};
				};
				/** @description A field is missing or invalid. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The video source has no title with that id. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The film or show is already on the user's shelf. */
				409: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The video source could not be reached. */
				502: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/me/videos/{id}": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Gets one of the signed-in user's films or shows. */
		get: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The shelf item's id. */
					id: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The film or show. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfVideoDto"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has no shelf item with that id. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		/** Replaces the signed-in user's fields on one of their films or shows. */
		put: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The shelf item's id. */
					id: string;
				};
				cookie?: never;
			};
			/** @description Cancels the request. */
			requestBody: {
				content: {
					"application/json": components["schemas"]["UpdateShelfItemRequest"];
					"text/json": components["schemas"]["UpdateShelfItemRequest"];
					"application/*+json": components["schemas"]["UpdateShelfItemRequest"];
				};
			};
			responses: {
				/** @description The changed shelf item. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfVideoDto"];
					};
				};
				/** @description A field is invalid. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has no shelf item with that id. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		post?: never;
		/** Removes a film or show from the signed-in user's shelf. */
		delete: {
			parameters: {
				query?: never;
				header?: never;
				path: {
					/** @description The shelf item's id. */
					id: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description The film or show was removed. */
				204: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": unknown;
					};
				};
				/** @description The caller is not signed in. */
				401: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
				/** @description The user has no shelf item with that id. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
	"/api/v1/profiles/{username}/videos": {
		parameters: {
			query?: never;
			header?: never;
			path?: never;
			cookie?: never;
		};
		/** Lists the films and shows on a profile, newest first. Private notes are left out. */
		get: {
			parameters: {
				query?: {
					/** @description Only items with this status, when given. */
					Status?: components["schemas"]["ProgressStatus"];
					/** @description The page to return, starting at 1. */
					Page?: number;
					/** @description The most items on a page, from 1 to 100. */
					PageSize?: number;
				};
				header?: never;
				path: {
					/** @description The profile's username. */
					username: string;
				};
				cookie?: never;
			};
			requestBody?: never;
			responses: {
				/** @description One page of the films and shows, with the total count; the page is empty when there are none. */
				200: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ShelfPageOfShelfVideoDto"];
					};
				};
				/** @description The username or a parameter is invalid. */
				400: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ValidationProblemDetails"];
					};
				};
				/** @description No profile has that username. */
				404: {
					headers: {
						[name: string]: unknown;
					};
					content: {
						"application/json": components["schemas"]["ProblemDetails"];
					};
				};
			};
		};
		put?: never;
		post?: never;
		delete?: never;
		options?: never;
		head?: never;
		patch?: never;
		trace?: never;
	};
}
export type webhooks = Record<string, never>;
export interface components {
	schemas: {
		AccessTokenResponse: {
			tokenType?: null | string;
			accessToken: string;
			/** Format: int64 */
			expiresIn: number;
			refreshToken: string;
		};
		/** @description Adds a book to the signed-in user's shelf. */
		AddShelfBookRequest: {
			/** @description Gets or initializes the book's id from a book search result. */
			bookId: string;
			/** @description Gets or initializes how far the user has got. Defaults to NotStarted. */
			status?: components["schemas"]["ProgressStatus"];
			/** @description Gets or initializes whether the copy is physical or digital. Defaults to Physical. */
			format?: components["schemas"]["CopyFormat"];
			/**
			 * Format: int32
			 * @description Gets or initializes the user's rating from 1 to 10, if any.
			 */
			rating?: null | number;
			/** @description Gets or initializes the user's private notes. They are not shown on the public profile. */
			notes?: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user started.
			 */
			startedOn?: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user finished; not before DateOnly? ShelfItemRequest.StartedOn.
			 */
			finishedOn?: null | string;
		};
		/** @description Adds a film or show to the signed-in user's shelf. */
		AddShelfVideoRequest: {
			/** @description Gets or initializes the IMDb identifier, such as tt0076759. */
			videoId: string;
			/** @description Gets or initializes how far the user has got. Defaults to NotStarted. */
			status?: components["schemas"]["ProgressStatus"];
			/** @description Gets or initializes whether the copy is physical or digital. Defaults to Physical. */
			format?: components["schemas"]["CopyFormat"];
			/**
			 * Format: int32
			 * @description Gets or initializes the user's rating from 1 to 10, if any.
			 */
			rating?: null | number;
			/** @description Gets or initializes the user's private notes. They are not shown on the public profile. */
			notes?: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user started.
			 */
			startedOn?: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user finished; not before DateOnly? ShelfItemRequest.StartedOn.
			 */
			finishedOn?: null | string;
		};
		/** @description A book returned by a book search. */
		BookDto: {
			/**
			 * @description Gets or initializes the book's identifier at its source: a Google Books volume id, or an Open Library
			 *     edition key such as OL7353617M. Pass it to GET /api/v1/books/{id}, or to add the book to a shelf.
			 */
			id: string;
			/** @description Gets or initializes the title. */
			title: null | string;
			/** @description Gets or initializes the subtitle of the book. */
			subtitle: null | string;
			/** @description Gets the authors of the book. */
			authors: string[];
			/** @description Gets or initializes the categories. */
			categories: string[];
			/** @description Gets or initializes additional information about the book. */
			description: null | string;
			/**
			 * Format: int32
			 * @description Gets or initializes the total number of pages in the book.
			 */
			pageCount: null | number;
			/** @description Gets or initializes the language associated with the book. */
			language: null | string;
			/** @description Gets or initializes the International Standard Book Number (ISBN-10). */
			isbn10: null | string;
			/** @description Gets or initializes the International Standard Book Number (ISBN-13). */
			isbn13: null | string;
			/** @description Gets or initializes the publisher of the book. */
			publisher: null | string;
			/** @description The publication date as the source gives it: a year, a year and month, or a full date. */
			publishedDate: null | string;
			/** @description Gets or initializes the URL of the small thumbnail. */
			smallThumbnail: null | string;
			/** @description Gets or initializes the thumbnail URL for the book. */
			thumbnail: null | string;
		};
		/**
		 * @description The kind of copy a user owns.
		 * @enum {unknown}
		 */
		CopyFormat: "Physical" | "Digital";
		/** @description Confirms deleting the signed-in user's account. */
		DeleteAccountRequest: {
			/** @description Gets or initializes the user's current password. */
			password: string;
		};
		EntityTagHeaderValue: {
			tag?: components["schemas"]["StringSegment"];
			isWeak?: boolean;
		};
		FileStreamResult: {
			fileStream?: components["schemas"]["Stream"];
			contentType?: null | string;
			fileDownloadName?: null | string;
			/** Format: date-time */
			lastModified?: null | string;
			entityTag?: null | components["schemas"]["EntityTagHeaderValue"];
			enableRangeProcessing?: boolean;
		};
		ForgotPasswordRequest: {
			email: string;
		};
		HttpValidationProblemDetails: {
			type?: null | string;
			title?: null | string;
			/** Format: int32 */
			status?: null | number;
			detail?: null | string;
			instance?: null | string;
			errors?: {
				[key: string]: string[];
			};
		};
		/** Format: binary */
		IFormFile: string;
		InfoRequest: {
			newEmail?: null | string;
			newPassword?: null | string;
			oldPassword?: null | string;
		};
		InfoResponse: {
			email: string;
			isEmailConfirmed: boolean;
		};
		/**
		 * @description The site a profile link points to. A link stores the platform and the user's handle there; the server builds the URL.
		 * @enum {unknown}
		 */
		LinkPlatform: "Website" | "Instagram" | "Twitch" | "Reddit" | "YouTube" | "TikTok" | "X" | "Bluesky" | "Mastodon" | "GitHub" | "Discord" | "Steam" | "Goodreads" | "StoryGraph" | "Letterboxd" | "Trakt" | "Imdb";
		LoginRequest: {
			email: string;
			password: string;
			twoFactorCode?: null | string;
			twoFactorRecoveryCode?: null | string;
		};
		ProblemDetails: {
			type?: null | string;
			title?: null | string;
			/** Format: int32 */
			status?: null | number;
			detail?: null | string;
			instance?: null | string;
		};
		/** @description A user's public profile. */
		ProfileDto: {
			/** @description Gets or initializes the public handle, used in profile URLs. */
			username: string;
			/** @description Gets or initializes the name shown on the profile. */
			displayName: null | string;
			/** @description Gets or initializes the free text about the user. */
			bio: null | string;
			/**
			 * @description Gets or initializes the URL of the profile image, or `null` when there is none.
			 *     The URL changes whenever the image does, so it can be cached.
			 */
			avatarUrl: null | string;
			/** @description Gets or initializes the links to the user's pages on other sites, in display order. */
			links: components["schemas"]["ProfileLinkDto"][];
			/**
			 * Format: date-time
			 * @description Gets or initializes when the profile was created.
			 */
			createdAt: string;
		};
		/** @description A profile's account on another site. */
		ProfileLinkDto: {
			/** @description Gets or initializes the site. */
			platform: components["schemas"]["LinkPlatform"];
			/** @description Gets or initializes the username or id on the site; for Website, the full URL. */
			handle: string;
			/** @description Gets or initializes the profile URL, built from the handle. `null` for Discord, which has no public profile pages. */
			url: null | string;
		};
		/** @description One page of profile search results, with the total number of matches. */
		ProfilePage: {
			/** @description The profiles on this page; empty past the last page. */
			items: components["schemas"]["ProfileSummaryDto"][];
			/**
			 * Format: int32
			 * @description The page number, starting at 1.
			 */
			page: number;
			/**
			 * Format: int32
			 * @description The most profiles on a page.
			 */
			pageSize: number;
			/**
			 * Format: int32
			 * @description How many profiles match, on all pages.
			 */
			totalCount: number;
		};
		/** @description A profile as shown in search results. */
		ProfileSummaryDto: {
			/** @description Gets or initializes the public handle, used in profile URLs. */
			username: string;
			/** @description Gets or initializes the name shown on the profile. */
			displayName: null | string;
			/** @description Gets or initializes the URL of the profile image, or `null` when there is none. */
			avatarUrl: null | string;
			/**
			 * Format: int32
			 * @description Gets or initializes how many books are on the profile's shelf.
			 */
			bookCount: number;
			/**
			 * Format: int32
			 * @description Gets or initializes how many films and shows are on the profile's shelf.
			 */
			videoCount: number;
		};
		/**
		 * @description How far a user has got with a book or video on their shelf.
		 * @enum {unknown}
		 */
		ProgressStatus: "NotStarted" | "InProgress" | "OnHold" | "Finished" | "Abandoned";
		RefreshRequest: {
			refreshToken: string;
		};
		RegisterRequest: {
			email: string;
			password: string;
		};
		ResendConfirmationEmailRequest: {
			email: string;
		};
		ResetPasswordRequest: {
			email: string;
			resetCode: string;
			newPassword: string;
		};
		/** @description An account on another site to show on the profile. */
		SaveProfileLinkRequest: {
			/** @description Gets or initializes the site. */
			platform?: components["schemas"]["LinkPlatform"];
			/**
			 * @description Gets or initializes the username or id on the site, with or without a leading @. A pasted profile URL works too.
			 *     For Mastodon use user@server; for Website, the full http or https URL.
			 */
			handle: string;
		};
		/** @description The profile fields the signed-in user sets. Creates the profile the first time. */
		SaveProfileRequest: {
			/**
			 * @description Gets or initializes the public handle, unique ignoring case: 3 to 30 letters, digits, dots, dashes or underscores.
			 *     Required when the profile is created. The username can never change after that, so on later saves leave it
			 *     out or send the current one exactly.
			 */
			username?: null | string;
			/** @description Gets or initializes the name shown on the profile. */
			displayName?: null | string;
			/** @description Gets or initializes the free text about the user. */
			bio?: null | string;
			/**
			 * @description Gets or initializes the user's accounts on other sites, in display order, at most one per platform.
			 *     Replaces the current links.
			 */
			links?: components["schemas"]["SaveProfileLinkRequest"][];
		};
		/** @description A book on a user's shelf. */
		ShelfBookDto: {
			/** @description Gets or initializes the book, as stored when it was first added to Shelfspace. */
			book: components["schemas"]["BookDto"];
			/**
			 * Format: uuid
			 * @description Gets or initializes the shelf item's id.
			 */
			id: string;
			/** @description Gets or initializes how far the user has got. */
			status: components["schemas"]["ProgressStatus"];
			/** @description Gets or initializes whether the copy is physical or digital. */
			format: components["schemas"]["CopyFormat"];
			/**
			 * Format: int32
			 * @description Gets or initializes the user's rating from 1 to 10, if any.
			 */
			rating: null | number;
			/** @description Gets or initializes the user's private notes. Always `null` on a public profile. */
			notes: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user started.
			 */
			startedOn: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user finished.
			 */
			finishedOn: null | string;
			/**
			 * Format: date-time
			 * @description Gets or initializes when the item was added to the shelf.
			 */
			addedAt: string;
			/**
			 * Format: date-time
			 * @description Gets or initializes when the item last changed.
			 */
			updatedAt: string;
		};
		/** @description One page of a shelf, with the total number of items that match the status filter. */
		ShelfPageOfShelfBookDto: {
			/** @description The items on this page, newest first; empty past the last page. */
			items: components["schemas"]["ShelfBookDto"][];
			/**
			 * Format: int32
			 * @description The page number, starting at 1.
			 */
			page: number;
			/**
			 * Format: int32
			 * @description The most items on a page.
			 */
			pageSize: number;
			/**
			 * Format: int32
			 * @description How many items match the status filter, on all pages.
			 */
			totalCount: number;
		};
		/** @description One page of a shelf, with the total number of items that match the status filter. */
		ShelfPageOfShelfVideoDto: {
			/** @description The items on this page, newest first; empty past the last page. */
			items: components["schemas"]["ShelfVideoDto"][];
			/**
			 * Format: int32
			 * @description The page number, starting at 1.
			 */
			page: number;
			/**
			 * Format: int32
			 * @description The most items on a page.
			 */
			pageSize: number;
			/**
			 * Format: int32
			 * @description How many items match the status filter, on all pages.
			 */
			totalCount: number;
		};
		/** @description A film or show on a user's shelf. */
		ShelfVideoDto: {
			/** @description Gets or initializes the film or show, as stored when it was first added to Shelfspace. */
			video: components["schemas"]["VideoDto"];
			/**
			 * Format: uuid
			 * @description Gets or initializes the shelf item's id.
			 */
			id: string;
			/** @description Gets or initializes how far the user has got. */
			status: components["schemas"]["ProgressStatus"];
			/** @description Gets or initializes whether the copy is physical or digital. */
			format: components["schemas"]["CopyFormat"];
			/**
			 * Format: int32
			 * @description Gets or initializes the user's rating from 1 to 10, if any.
			 */
			rating: null | number;
			/** @description Gets or initializes the user's private notes. Always `null` on a public profile. */
			notes: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user started.
			 */
			startedOn: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user finished.
			 */
			finishedOn: null | string;
			/**
			 * Format: date-time
			 * @description Gets or initializes when the item was added to the shelf.
			 */
			addedAt: string;
			/**
			 * Format: date-time
			 * @description Gets or initializes when the item last changed.
			 */
			updatedAt: string;
		};
		/** Format: binary */
		Stream: string;
		StringSegment: {
			buffer?: null | string;
			/** Format: int32 */
			offset?: number;
			/** Format: int32 */
			length?: number;
			value?: null | string;
			hasValue?: boolean;
		};
		TwoFactorRequest: {
			enable?: null | boolean;
			twoFactorCode?: null | string;
			resetSharedKey?: boolean;
			resetRecoveryCodes?: boolean;
			forgetMachine?: boolean;
		};
		TwoFactorResponse: {
			sharedKey: string;
			/** Format: int32 */
			recoveryCodesLeft: number;
			recoveryCodes?: null | string[];
			isTwoFactorEnabled: boolean;
			isMachineRemembered: boolean;
		};
		/** @description Replaces the user's fields on a book or video on their shelf. */
		UpdateShelfItemRequest: {
			/** @description Gets or initializes how far the user has got. Defaults to NotStarted. */
			status?: components["schemas"]["ProgressStatus"];
			/** @description Gets or initializes whether the copy is physical or digital. Defaults to Physical. */
			format?: components["schemas"]["CopyFormat"];
			/**
			 * Format: int32
			 * @description Gets or initializes the user's rating from 1 to 10, if any.
			 */
			rating?: null | number;
			/** @description Gets or initializes the user's private notes. They are not shown on the public profile. */
			notes?: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user started.
			 */
			startedOn?: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the day the user finished; not before DateOnly? ShelfItemRequest.StartedOn.
			 */
			finishedOn?: null | string;
		};
		ValidationProblemDetails: {
			type?: null | string;
			title?: null | string;
			/** Format: int32 */
			status?: null | number;
			detail?: null | string;
			instance?: null | string;
			errors?: {
				[key: string]: string[];
			};
		};
		/** @description The details of a film or show. */
		VideoDto: {
			/** @description Gets or initializes the IMDb identifier, such as tt0076759. */
			imdbId: string;
			/** @description Gets or initializes the title. */
			title: null | string;
			/** @description Gets or initializes whether this is a film or a show. */
			type: components["schemas"]["VideoType"];
			/** @description The year as the source gives it: a single year for a film, a range such as 2019–2023 for a show. */
			year: null | string;
			/**
			 * Format: date
			 * @description Gets or initializes the release date of a film, or the first air date of a show.
			 */
			released: null | string;
			/**
			 * Format: int32
			 * @description Gets or initializes the running time in minutes: of the film, or of an episode of a show.
			 */
			runtimeMinutes: null | number;
			/**
			 * Format: int32
			 * @description Gets or initializes the number of seasons. Set for shows only.
			 */
			totalSeasons: null | number;
			/** @description Gets or initializes the genres. */
			genres: string[];
			/** @description Gets or initializes the directors. Usually empty for shows. */
			directors: string[];
			/** @description Gets or initializes the writers, or the creators of a show. */
			writers: string[];
			/** @description Gets or initializes the main cast. */
			actors: string[];
			/** @description Gets or initializes the plot summary. */
			plot: null | string;
			/** @description Gets or initializes the spoken languages. */
			languages: string[];
			/** @description Gets or initializes the poster image URL. */
			poster: null | string;
		};
		/** @description A film or show returned by a video search. Fetch it by string VideoSummaryDto.ImdbId for the details. */
		VideoSummaryDto: {
			/** @description Gets or initializes the IMDb identifier, such as tt0076759. */
			imdbId: string;
			/** @description Gets or initializes the title. */
			title: null | string;
			/** @description Gets or initializes whether this is a film or a show. */
			type: components["schemas"]["VideoType"];
			/** @description The year as the source gives it: a single year for a film, a range such as 2019–2023 for a show. */
			year: null | string;
			/** @description Gets or initializes the poster image URL. */
			poster: null | string;
		};
		/**
		 * @description Whether a video is a film or a show.
		 * @enum {unknown}
		 */
		VideoType: "Movie" | "Series";
	};
	responses: never;
	parameters: never;
	requestBodies: never;
	headers: never;
	pathItems: never;
}
export type $defs = Record<string, never>;
export interface operations {
	"MapIdentityApi-/api/v1/auth/confirmEmail": {
		parameters: {
			query: {
				userId: string;
				code: string;
				changedEmail?: string;
			};
			header?: never;
			path?: never;
			cookie?: never;
		};
		requestBody?: never;
		responses: {
			/** @description OK */
			200: {
				headers: {
					[name: string]: unknown;
				};
				content?: never;
			};
		};
	};
}
