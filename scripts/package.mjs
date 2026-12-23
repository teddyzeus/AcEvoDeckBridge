// Builds the download package of the bridge, in bridge/publication/ (ignored by git):
//   AcEvoBridge-<version>-win-x64.zip, SHA256SUMS.txt and release-notes-<version>.md.
//
//   node scripts/package.mjs [--tag v1.2.3]
//
// In order, stopping at the first failure: versions agree (project, changelog, README, and the tag if given),
// all tests pass, the self-contained executable is published and reports the right version, then the files are written.
// Nothing is sent anywhere. Requires Node.js 22 or later and the .NET 8 SDK, on Windows.
import { execFileSync, spawnSync } from "node:child_process";
import { createHash } from "node:crypto";
import { existsSync, mkdirSync, readdirSync, readFileSync, statSync, writeFileSync } from "node:fs";
import path from "node:path";
import { crc32, deflateRawSync } from "node:zlib";

// This script lives in scripts/ of the public repository, next to bridge/. It also runs from the working copy it is generated from.
const here = import.meta.dirname;
const publicLayout = existsSync(path.join(here, "..", "bridge", "AcEvoBridge.sln"));
const docs = path.resolve(here, "..");
const bridge = publicLayout ? path.resolve(here, "..", "bridge") : path.resolve(here, "..", "..");
const output = path.join(bridge, "publication");
const exe = path.join(output, "AcEvoBridge.exe");

/** Text files of the package, as named inside the zip. */
const TEXTS = ["README.md", "docs/installation-fr.md", "LICENSE", "THIRD-PARTY-NOTICES.md", "CHANGELOG.md"];
/** Images of the guide, copied as they are, so that it shows them outside GitHub too. */
const IMAGES = existsSync(path.join(docs, "docs", "images")) ? readdirSync(path.join(docs, "docs", "images")).filter((name) => name.endsWith(".png")).sort().map((name) => `docs/images/${name}`) : [];

function refuse(problems) {
	console.error(`Package refused, nothing written:\n${problems.map((problem) => `  - ${problem}`).join("\n")}`);
	process.exit(1);
}

function run(command, args) {
	console.log(`> ${command} ${args.join(" ")}`);
	const result = spawnSync(command, args, { stdio: "inherit" });
	if (result.status !== 0) refuse([`${command} ${args[0]} failed (${result.error?.message ?? `exit code ${result.status}`})`]);
}

// ─── Arguments ──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────

const args = process.argv.slice(2);
if (!(args.length === 0 || (args.length === 2 && args[0] === "--tag"))) refuse(["usage: node scripts/package.mjs [--tag v1.2.3]"]);
const tag = args[1];

// ─── Versions and texts ─────────────────────────────────────────────────────────────────────────────────────────────────────────────

const problems = [];
const texts = new Map();
for (const name of TEXTS) {
	const file = path.join(docs, name);
	if (existsSync(file)) texts.set(name, readFileSync(file, "utf8").replaceAll("\r\n", "\n"));
	else problems.push(`${name} is missing`);
}

const project = readFileSync(path.join(bridge, "src", "AcEvoBridge", "AcEvoBridge.csproj"), "utf8");
const version = project.match(/<Version>(\d+\.\d+\.\d+)<\/Version>/)?.[1];
if (!version) problems.push("AcEvoBridge.csproj: no <Version>x.y.z</Version>");

const changelog = texts.get("CHANGELOG.md") ?? "";
const heading = changelog.match(/^## (\d+\.\d+\.\d+)\b.*$/m);
if (heading?.[1] !== version) problems.push(`CHANGELOG.md: latest entry is ${heading?.[1] ?? "missing"}, project version is ${version}`);
if (texts.has("README.md") && !texts.get("README.md").toLowerCase().includes(`version ${version}`)) problems.push(`README.md: does not say "version ${version}"`);
if (tag !== undefined && tag !== `v${version}`) problems.push(`tag ${tag} does not match project version ${version} (expected v${version})`);
if (problems.length) refuse(problems);

const start = heading.index + heading[0].length;
const next = changelog.slice(start).search(/^## /m);
const notes = changelog.slice(start, next < 0 ? undefined : start + next).trim();

// ─── Tests and executable ───────────────────────────────────────────────────────────────────────────────────────────────────────────

run("dotnet", ["test", path.join(bridge, "AcEvoBridge.sln"), "-nologo"]);
run("dotnet", ["publish", path.join(bridge, "src", "AcEvoBridge"), "-p:PublishProfile=autonome", "-nologo"]);

// --version prints the version and exits: nothing is opened or written.
const reported = execFileSync(exe, ["--version"], { encoding: "utf8", stdio: ["ignore", "pipe", "pipe"], timeout: 30_000 }).trim();
if (reported !== `AcEvoDeck Bridge ${version}`) refuse([`AcEvoBridge.exe --version says "${reported}", expected "AcEvoDeck Bridge ${version}"`]);

// ─── Zip ────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────

/** Minimal zip writer. Every entry carries the same date, the executable's: the same executable gives the same zip. */
function zip(entries, date) {
	const time = (date.getUTCHours() << 11) | (date.getUTCMinutes() << 5) | (date.getUTCSeconds() >> 1);
	const day = ((date.getUTCFullYear() - 1980) << 9) | ((date.getUTCMonth() + 1) << 5) | date.getUTCDate();
	const locals = [];
	const centrals = [];
	let offset = 0;
	for (const { name, data } of entries) {
		const packed = deflateRawSync(data, { level: 9 });
		const stored = packed.length >= data.length;
		const body = stored ? data : packed;
		const fileName = Buffer.from(name, "utf8");
		const fields = (header) => {
			header.writeUInt16LE(0x0800, 0); // flags: UTF-8 names
			header.writeUInt16LE(stored ? 0 : 8, 2);
			header.writeUInt16LE(time, 4);
			header.writeUInt16LE(day, 6);
			header.writeUInt32LE(crc32(data), 8);
			header.writeUInt32LE(body.length, 12);
			header.writeUInt32LE(data.length, 16);
			header.writeUInt16LE(fileName.length, 20);
			return header;
		};
		const local = Buffer.alloc(30);
		local.writeUInt32LE(0x04034b50, 0);
		local.writeUInt16LE(20, 4);
		fields(local.subarray(6));
		locals.push(local, fileName, body);

		const central = Buffer.alloc(46);
		central.writeUInt32LE(0x02014b50, 0);
		central.writeUInt16LE(20, 4);
		central.writeUInt16LE(20, 6);
		fields(central.subarray(8));
		central.writeUInt32LE(offset, 42);
		centrals.push(central, fileName);
		offset += local.length + fileName.length + body.length;
	}
	const directory = Buffer.concat(centrals);
	const end = Buffer.alloc(22);
	end.writeUInt32LE(0x06054b50, 0);
	end.writeUInt16LE(entries.length, 8);
	end.writeUInt16LE(entries.length, 10);
	end.writeUInt32LE(directory.length, 12);
	end.writeUInt32LE(offset, 16);
	return Buffer.concat([...locals, directory, end]);
}

const sha256 = (data) => createHash("sha256").update(data).digest("hex");
const exeData = readFileSync(exe);
const zipName = `AcEvoBridge-${version}-win-x64.zip`;
const zipData = zip(
	[{ name: "AcEvoBridge.exe", data: exeData }, ...TEXTS.map((name) => ({ name, data: Buffer.from(texts.get(name), "utf8") })), ...IMAGES.map((name) => ({ name, data: readFileSync(path.join(docs, name)) }))],
	statSync(exe).mtime,
);
const sums = { [zipName]: sha256(zipData), "AcEvoBridge.exe": sha256(exeData) };

mkdirSync(output, { recursive: true });
writeFileSync(path.join(output, zipName), zipData);
writeFileSync(path.join(output, "SHA256SUMS.txt"), Object.entries(sums).map(([name, hash]) => `${hash}  ${name}\n`).join(""));
writeFileSync(path.join(output, `release-notes-${version}.md`),
	`${notes}\n\nSHA-256:\n\n- \`${zipName}\`: \`${sums[zipName]}\`\n- \`AcEvoBridge.exe\` (inside the zip): \`${sums["AcEvoBridge.exe"]}\`\n`);

console.log(`\nPackage ${version} written in ${output}:`);
for (const [name, hash] of Object.entries(sums)) console.log(`  ${hash}  ${name}`);
console.log(`  SHA256SUMS.txt, release-notes-${version}.md`);
