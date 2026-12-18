## Drive Component

Reads input from a connected gamepad or controller and applies a selected control scheme to set the rover's left and right wheel speeds.

![](images/Drive.png)

1. Toggle for enabling or disabling commands to the rover.
2. Dropdown for selecting the input-mapping scheme:
   - `Flightstick`: One stick controls throttle; two buttons control spinning in place.
   - `Xboxpower`: One stick controls speed and turning; the D-pad nudges the rover forward or backward.
   - `Xboxtank`: The left and right sticks independently control the left and right wheel speeds.
3. Dropdown for selecting the connected gamepad or controller.
4. Progress bars and numeric readouts for motor speeds. The upper pair represents left motors and the lower pair right motors. Positive speeds fill to the right; negative speeds fill to the left. Values are percentages of maximum rover speed as sent over RoveComm.
5. Slider for setting the joystick dead zone, below which input is ignored to prevent drift and noise.
6. Slider for setting the maximum manual drive speed as a percentage of maximum rover speed. Buttons select preset limits.
