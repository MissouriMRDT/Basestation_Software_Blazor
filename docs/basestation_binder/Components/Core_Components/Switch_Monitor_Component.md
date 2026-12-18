## Switch Monitor Component

Displays signal-band utilization and port throughput for the rover-side or Basestation-side network switch. It can also run a service that pulls and logs switch telemetry.

![](images/SwitchMonitor.png)

- Selects which network switch to display.
- Provides login credentials for the rover-side and Basestation-side switches, required to gather the displayed data.
- Starts the telemetry service that reads switch data.
- Enables logging of pulled switch telemetry.

Connection states shown on switch ports:

- **Not connected:** No connection is shown.
- **Routed (red):** A special mode enabled through the switch configuration interface. The port operates at layer 3, handling IP packets and dropping Ethernet frames to conserve wireless bandwidth. The guide notes that the Rockets are connected to these ports.
- **VLAN2 (green), VLAN3 (blue), VLAN4 (yellow), VLAN100 (purple):** Virtual LAN assignments. A port assigned to a VLAN can communicate only with devices on that VLAN. VLAN3, VLAN4, and VLAN100 follow the same behavior described for VLAN2.

The display also shows relative utilization of each available wireless band.
