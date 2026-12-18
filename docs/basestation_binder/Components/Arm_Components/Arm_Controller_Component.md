
## Arm Controller Component

Enables manual control over the arm via a gamepad or controller.

![](images/ArmController.png)

1. Toggle for enabling/disabling whether or not commands are sent to the physical arm.

2. Dropdown for selecting the gamepad or controller to use.

3. Direct controller input values per each degree of freedom. Values are clamped based on the degree of freedom represented.

4. The target arm position per joint to which each will attempt to relocate. If the absolute difference between the controller value and arm value is greater than the max delta, the target value will be set to the arm value, effectively preventing motion in the joint. Otherwise, the target position is set to the controller position. If a joint exceeds the maximum speed set for it, the target position relative to the current position will be reduced automatically to slow overall speed.

5. Actual arm position values per each joint or degree of freedom.

6. Fields for setting how much discrepancy is allowed between the target position of a joint and its actual position. If this is exceeded for a given joint, the corresponding field is highlighted yellow and the target position is set to the current arm position to prevent further motion. This helps prevent runaway motors from causing physical damage due to software latency or related issues.

7. Fields for setting how fast each joint is allowed to move. If a user attempts to exceed any of the limits, the speed will be clamped to the value provided and the field itself will be highlighted yellow as a warning.
