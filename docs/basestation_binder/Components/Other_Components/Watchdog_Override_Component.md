## Watchdog Override Component

Enables or disables the Teleop Watchdog for different rover boards. The watchdog stops the corresponding motors if the expected RoveComm packet has not arrived for more than 100 ms. For example, if Basestation-to-rover communication is lost while driving, the Core Board stops the drivetrain after the timeout.

![](images/WatchdogOverride.png)

The guide recommends leaving watchdogs enabled except during testing or debugging:

- **Core:** Stops drivetrain and gimbal motors.
- **Signal Stack:** Stops the signal-stack rotation motor.
- **Arm:** Stops arm-joint motors.
- **Auger:** Stops the Auger Gantry.
- **Raman:** Stops the Instruments Gantry.
