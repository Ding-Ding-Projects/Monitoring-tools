# Private network sign-in page

Runs beside an appliance image's app on its own port and joins the device to a Tailscale network through Tailscale's
normal browser sign-in. Only the app's name and the two ports change per instance (`APP_NAME`, `APP_PORT`,
`LOGIN_PORT`; `TS_HOSTNAME` names the device).

- **Start sign-in** runs `tailscale up` against `tailscaled` over its shared socket and shows Tailscale's https
  sign-in link. The password, any code and consent are typed only on Tailscale's own page.
- Waiting, joined and failed come from `tailscale status`. Once joined the page shows the network name, the device's
  address and the app's links, each listed only after a real request to it answered.
- No auth key or token is accepted, stored or logged; Funnel and Serve are never used.
- Only loopback, private, link-local and Tailscale addresses are answered. Every change needs the page's own header
  and, when sent, a matching `Origin`. Strict `Content-Security-Policy`, `nosniff`, `no-referrer` and `no-store`.

`go test ./...` runs eight tests against a stand-in `tailscale` command line.
