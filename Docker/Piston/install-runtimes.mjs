import http from 'node:http';
import https from 'node:https';

const url = process.env.PISTON_URL ?? 'http://piston:2000';
const packages = [
  ['gcc', 'c++', process.env.PISTON_CPP_VERSION],
  ['python', 'python', process.env.PISTON_PYTHON_VERSION],
  ['java', 'java', process.env.PISTON_JAVA_VERSION],
];

// Use the local runtime list so a restart does not require the package catalog.
const missing = await missingRuntimes();
for (const [name, , version] of missing) {
  console.log(`Installing ${name} ${version}...`);
  await install(name, version);
}

if (missing.length && (await missingRuntimes()).length) {
  throw new Error('Some configured Piston runtimes are still missing.');
}

console.log('C++, Python and Java runtimes are ready.');

async function missingRuntimes() {
  const response = await fetch(`${url}/api/v2/runtimes`, { signal: AbortSignal.timeout(30000) });
  if (!response.ok) throw new Error('Could not verify installed runtimes.');

  const runtimes = await response.json();
  return packages.filter(([, language, version]) => {
    if (!version) throw new Error(`Missing version for ${language}.`);
    return !runtimes.some(runtime => runtime.language === language && runtime.version === version);
  });
}

// Large compiler downloads can exceed fetch's default response-header timeout.
function install(language, version) {
  return new Promise((resolve, reject) => {
    const endpoint = new URL('/api/v2/packages', url);
    const transport = endpoint.protocol === 'https:' ? https : http;
    const request = transport.request(endpoint, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      signal: AbortSignal.timeout(1800000),
    }, response => {
      response.resume();
      response.on('end', () => {
        if (response.statusCode >= 200 && response.statusCode < 300) resolve();
        else reject(new Error(`Could not install ${language} ${version} (HTTP ${response.statusCode}).`));
      });
      response.on('error', reject);
    });

    request.on('error', reject);
    request.end(JSON.stringify({ language, version }));
  });
}
