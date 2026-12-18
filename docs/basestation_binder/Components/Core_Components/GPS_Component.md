## GPS Component

Displays the position and rotation reported by the Core Board. Position accuracy depends on the use of differential GPS.

| Field | Description |
| --- | --- |
| **Lat** | Latitude. |
| **Lon** | Longitude. |
| **Alt** | Altitude. |
| **Satellites** | Number of satellites tracked at the current position. |
| **N** | Cardinal heading direction. |
| **Hdg** | Heading. |
| **Horiz [m]** | Latitude accuracy. |
| **Vert [m]** | Longitude accuracy. |
| **Fix** | GPS fix type. |

The fix states described in the guide are:

- **No:** The receiver cannot see enough satellites to calculate a position.
- **Dead Reckoning:** Estimates position from a previously known position and sensor data (such as an IMU, wheel encoders, or compass) without active satellite tracking.
- **2D GNSS:** Exactly three satellites are tracked; latitude and longitude are available, but altitude is not.
- **3D GNSS:** Four or more satellites are tracked; latitude, longitude, and altitude are available.
- **GNSS+DeadRkn:** Combines satellite data with inertial sensors to maintain positioning when satellite signals are temporarily lost.
- **Time (Time-Only Fix):** Uses satellite signals to synchronize time rather than calculate location.
- **Undefined:** An unrecognized fix state.
