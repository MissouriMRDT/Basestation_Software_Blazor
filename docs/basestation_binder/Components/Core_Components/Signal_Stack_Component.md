## Signal Stack Component

Controls signal-stack rotation using a connected gamepad and onscreen buttons. The guide marks this component as tentative.

![](images/SignalStack.png)

- **Packet toggle:** Enables or disables sending RoveComm packets. Green indicates on (the default); red indicates off.
- **Gamepad:** Selects the controlling device. Selecting any value other than `None` puts the rover in Teleop mode.
- **Deadzone:** Sets the gamepad-stick threshold, as a fraction of maximum input (1 = 100%), below which input is ignored.
- **Rotation position:** Sets the absolute signal-stack rotation in degrees.
- **Automatic tracking:** Optionally tracks the rover from the signal station when the Basestation latitude and longitude are provided.
