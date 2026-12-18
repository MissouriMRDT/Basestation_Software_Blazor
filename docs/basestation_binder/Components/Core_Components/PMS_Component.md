## PMS Component

Displays rover battery telemetry and provides remote reboot, E-STOP, and SUICIDE controls.

![](images/PMS.png)

- Buttons individually disable power to the Motor, Core, and Aux system buses.
- **Pack Capacity:** Reported battery pack capacity.
- **Thermal Board:** Fan speed and temperature in Celsius.
- **Pack Current:** Total current drawn from the battery.
- **Motor / Core / Aux:** Current drawn by the corresponding bus.
- **Radio M2 / Radio M9 / Network Switch:** Current drawn by each device.
- **Pack Voltage:** Total battery voltage. A fully charged battery should read approximately 24 V.
- **C1-C6:** Voltage of each battery cell.
- **Reboot:** Power-cycles all rover systems, including the network.
- **E-STOP:** Powers off all systems except the network and PMS.
- **SUICIDE:** Powers off all systems except the PMS. The rover must be physically rebooted afterward.
