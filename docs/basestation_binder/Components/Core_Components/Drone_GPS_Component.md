## Drone GPS Component

Displays drone GPS data, including latitude and longitude in degrees and altitude in meters.

| Field | Description |
| --- | --- |
| **Lat** | Latitude. |
| **Lon** | Longitude. |
| **Alt** | Altitude. |
| **Satellites** | Number of satellites connected at the current position. |
| **N** | Cardinal heading direction. |
| **Hdg** | Heading. |
| **Horiz [m]** | Latitude accuracy. |
| **Vert [m]** | Longitude accuracy. |
| **Hdg [ ]** | Heading accuracy (unit not specified in the guide). |
| **Fix** | GPS fix type. |

The guide describes these fix types using the older SimpleRTK u-blox module. Since that hardware is no longer used, it notes that the values need to be redefined to match ArduPilot:

- **No GPS:** The flight controller or system cannot communicate with the GPS module.
- **No Fix:** The module is communicating but has not acquired enough satellites for a position.
- **2D GNSS:** Exactly three satellites; latitude and longitude are available, but not altitude.
- **3D GNSS:** Four or more satellites; latitude, longitude, and altitude are available.
- **DGPS:** Differential corrections (such as SBAS, WAAS, or EGNOS) are used; the guide describes accuracy under one meter.
- **RTK Float:** Carrier-phase ambiguities are not yet resolved; the guide describes roughly 10-50 cm accuracy while the solution stabilizes.
- **RTK Fixed:** Carrier-phase ambiguities are resolved; the guide describes centimeter-level accuracy (about 1-2 cm).
- **Static Fixed:** The module is configured as a stationary base station and averages its position for use as a reference.
- **PPP Fixed:** Precise satellite clock and orbit corrections are used without a nearby base station; the guide notes convergence can take 20-30 minutes.
- **Undefined:** An unrecognized fix state.
