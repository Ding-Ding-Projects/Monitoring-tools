# Monitoring Tools HTTP interfaces

Import [Monitoring Tools.postman_collection.json](MonitoringTools.postman_collection.json) into Postman and set
`loginBaseUrl` and `appBaseUrl` to the addresses shown by your deployer. The collection covers the appliance sign-in
service and the health route for a generated site. The main desktop application does not expose an HTTP API for
other clients.

The [HTTP interfaces guide](../features/tools/appliance-http.md) explains the requests, response states, and how to
verify a deployment. The [sign-in handler](../../appliance/kit/tailscale-login/main.go) defines the runtime behavior.
