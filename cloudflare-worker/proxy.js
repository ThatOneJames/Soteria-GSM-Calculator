// Cloudflare Worker: HTTPS proxy in front of the MonsterASP backend.
//
// MonsterASP's soteriagsmcalculator.runasp.net doesn't serve valid HTTPS yet, so a
// browser on an HTTPS page (Firebase Hosting) can't call it directly
// (mixed-content block). This Worker runs server-side, so it can call the
// plain-HTTP backend itself and hand the result back to the browser over
// HTTPS, under the Worker's own *.workers.dev domain.
//
// Deploy: Cloudflare dashboard -> Workers & Pages -> Create Worker ->
// paste this file's contents -> Deploy. No wrangler/CLI login needed.

const BACKEND_ORIGIN = 'http://soteriagsmcalculator.runasp.net';

const CORS_HEADERS = {
  'Access-Control-Allow-Origin': '*',
  'Access-Control-Allow-Methods': 'GET, POST, OPTIONS',
  'Access-Control-Allow-Headers': 'Content-Type',
};

export default {
  async fetch(request) {
    if (request.method === 'OPTIONS') {
      return new Response(null, { headers: CORS_HEADERS });
    }

    const url = new URL(request.url);
    const targetUrl = `${BACKEND_ORIGIN}${url.pathname}${url.search}`;

    const body = request.method === 'GET' || request.method === 'HEAD'
      ? undefined
      : await request.text();

    const backendResponse = await fetch(targetUrl, {
      method: request.method,
      headers: { 'Content-Type': request.headers.get('Content-Type') || 'application/json' },
      body,
    });

    const responseBody = await backendResponse.text();

    return new Response(responseBody, {
      status: backendResponse.status,
      headers: {
        'Content-Type': backendResponse.headers.get('Content-Type') || 'application/json',
        ...CORS_HEADERS,
      },
    });
  },
};
