// Generates src/api/schema.d.ts from the server's OpenAPI document.
// Usage: npm run api:types -- [url-or-file]   (default: http://localhost:5406/openapi/v1.json)
//
// Two touch-ups make the types nicer to use than the raw document:
// - ASP.NET Core describes ints as "integer or numeric string"; they are always numbers in responses.
// - Response records (*Dto, *Page) always carry every property, so all their properties are marked required.
import { readFile, writeFile } from 'node:fs/promises';
import openapiTS, { astToString } from 'openapi-typescript';

const source = process.argv[2] ?? 'http://localhost:5406/openapi/v1.json';
const text = /^https?:/.test(source) ? await (await fetch(source)).text() : await readFile(source, 'utf8');
const document = JSON.parse(text);

const fixIntegers = (node) => {
	if (Array.isArray(node)) {
		node.forEach(fixIntegers);
	} else if (node && typeof node === 'object') {
		if (Array.isArray(node.type) && node.type.includes('integer') && node.type.includes('string')) {
			node.type = node.type.filter((type) => type !== 'string');
			if (node.type.length === 1) {
				node.type = node.type[0];
			}
			delete node.pattern;
		}
		Object.values(node).forEach(fixIntegers);
	}
};
fixIntegers(document);

for (const [name, schema] of Object.entries(document.components?.schemas ?? {})) {
	if (/(Dto|Page)$/.test(name) || /^(ShelfPageOf|ProfilePage)/.test(name)) {
		schema.required = Object.keys(schema.properties ?? {});
	}
}

// The repo indents with tabs; openapi-typescript prints four spaces.
const output = astToString(await openapiTS(document)).replace(/^(?: {4})+/gm, (indent) => '\t'.repeat(indent.length / 4));
await writeFile(new URL('../src/api/schema.d.ts', import.meta.url), output);
console.log(`Wrote src/api/schema.d.ts from ${source}`);
