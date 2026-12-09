# Appliance and generated site HTTP interfaces

Use the [Monitoring Tools Postman collection](../../api/MonitoringTools.postman_collection.json) to check a site
you generated or the Tailscale sign-in page on your appliance. Import the collection, then set `appBaseUrl` to the
deployed site and `loginBaseUrl` to the separate sign-in service. Use the addresses and ports displayed by the
deployment tool.

## Check reachability

`GET /health` on the generated site returns `200` with `ok`. The sign-in service has its own `GET /health` route
with the same status and text. An answer from either route establishes reachability of that service. To verify
tailnet membership, call `GET /api/state` on the sign-in service and look for `stage: joined` and a verified link.

## Read or change sign-in state

| Request | Result |
| --- | --- |
| `GET /` | Opens the sign-in page. |
| `GET /app.js` | Reads the sign-in page's script. |
| `GET /api/state` | Reports `ready`, `waiting`, `joined`, or `failed`, along with the app name and both ports. It includes the sign-in URL, network and address, verified links, or a reason when applicable. |
| `POST /api/start` | Starts sign-in. Poll state, then open its sign-in link and complete approval on the Tailscale page. |
| `POST /api/cancel` | Cancels an in-progress sign-in. |
| `POST /api/signout` | Disconnects the appliance from its tailnet. |

Use the sign-in service from the approved local network or tailnet. The POST requests in the collection include
`X-Sign-In-Page: 1`. A browser's `Origin` must match the service. Successful actions return `204`. An action with
the wrong method returns `405`, an invalid request source returns `403`, and a failed action returns `500`.
Enter passwords and approval codes only on Tailscale's page and keep one-time sign-in URLs private.
