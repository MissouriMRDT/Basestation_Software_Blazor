## Gimbals Component

Controls each camera gimbal using a connected gamepad and displays gimbal telemetry. Gamepad axes can be assigned manually, and controls can be enabled or disabled individually to adjust one axis without affecting the others.

![](images/Gimbals.png)

- **Packet toggle:** Enables or disables sending RoveComm packets. Green indicates on (the default); red indicates off.
- **Gamepad:** Selects the controlling device. Selecting any value other than `None` puts the rover in Teleop mode.
- **Speed multiplier:** Sets gimbal movement speed.
- **Deadzone:** Sets the gamepad-stick threshold, as a fraction of maximum input (1 = 100%), below which input is ignored to prevent drift and noise.
