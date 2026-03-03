# Track Specification: Network Accessibility Configuration

## Overview
The application is currently unreachable from other machines on the network because it binds to `localhost` by default. This track will update the configuration to allow binding to all network interfaces (`0.0.0.0`) and make the port configurable, defaulting to `5144`.

## Functional Requirements
- **Configurable Bindings:** The Web API must allow the binding URL and port to be configured via `appsettings.json`.
- **Network Interface Support:** By default, the app should listen on `http://0.0.0.0:5144` to allow access from any IP on the network.
- **Port Visibility:** Ensure the port being used is logged at startup to help users identify the correct address.

## Non-Functional Requirements
- **Security:** While binding to `0.0.0.0` increases accessibility, users should be warned (via logs) that the app is now listening on the public network.

## Acceptance Criteria
- [ ] The Web API binds to `http://0.0.0.0:5144` by default when running the published executable.
- [ ] The binding URL/Port can be overridden in `appsettings.json` using a `Urls` key.
- [ ] The application is accessible via its network IP (e.g., `http://192.168.x.x:5144`) if the firewall allows it.
