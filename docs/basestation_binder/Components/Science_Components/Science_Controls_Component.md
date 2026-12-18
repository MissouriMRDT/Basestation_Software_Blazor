## Science Controls Component

Controls selected Science System components using onscreen buttons and a gamepad.

![](images/ScienceControls.png)

- **Packet toggle:** Enables or disables sending RoveComm packets. Green indicates on (the default); red indicates off.
- **Gamepad:** Selects the controlling device. Selecting any value other than `None` puts the rover in Teleop mode.
- **Deadzone:** Sets the gamepad-stick threshold, as a fraction of maximum input (1 = 100%), below which joystick input is ignored.
- **Gantry calibration:** Runs the Auger and Instruments Gantry to their limits to calibrate them. The gantries cannot be driven until calibrated. **Before calibrating, ensure the gantry paths are clear of hands and other objects.**
- **Limit switches:** Enables or disables the physical limit switches for the Auger and Instruments Gantry. The switches stop movement when a gantry reaches its physical limit to help prevent damage.
- **Auger telemetry:** Displays auger current in amps and rotational speed in RPM.
- **Soil routing:** Moves a servo to route soil from the auger to either Autofluorescence (AF) or the soil cache. The displayed number indicates the selected fixed position.
- **LED and Filter:** Selects the laser LED wavelength and polarizer wavelength. Values are mutually exclusive. Set the intensity with the sliders next to the non-white laser before sending its enable command. The laser is enabled only for a limited time; the remaining time is shown by the LED Timeout label.
