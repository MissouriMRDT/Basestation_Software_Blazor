## Arm Controls Component

Provides comprehensive manual control of the arm with a gamepad or controller.

![](images/ArmControls.png)

1. Toggle for enabling or disabling commands to the physical arm.

2. Dropdown for selecting the control mode:
   - `OpenLoopController` maps inputs directly to motor speed, proportional to joystick displacement.
   - `TargetAnglesController` adjusts each joint's target angle based on joystick position.
   - `IKWristController` moves the wrist or gripper relative to its own frame of reference.
   - `IKWorldController` moves the wrist or gripper relative to the rover chassis.
   - `IKTool` is intended for precise alignment at the tip of an elongated tool.

3. Dropdown for selecting the gamepad or controller.

4. Dropdown for selecting a preset configuration.

5. Field for naming a new preset.

6. Button for creating a preset.

7. Button for saving changes to the selected preset.

8. Button for deleting the selected preset.

9. Safety controls:
   - `STOP` disables software output to the physical arm and turns off item 1.
   - `ESTOP` asks the Power Management System (PMS) board to disable power to the arm.
   - `UNESTOP` asks the PMS board to re-enable power to the arm.

10. Calibration buttons for setting the origin position of selected joints. `Calibrate X` sets the X joint origin; `Calibrate J6` sets the J6 joint origin.

11. Sliders and fields for setting the speed of each arm joint.

12. Slider for setting the controller deadzone. Deflections below the threshold produce zero movement commands to reduce drift and noise.

13. Joint-limit monitor. Indicators are dim red within the safe range and yellow/orange when a limit is exceeded. Motion is disabled by default after a limit is exceeded; the corresponding toggles can disable this safeguard. The green buttons update the limits. The two safeguards are the software soft limit and the physical limit switches.

14. Monitor for the current and target positions of each joint.
