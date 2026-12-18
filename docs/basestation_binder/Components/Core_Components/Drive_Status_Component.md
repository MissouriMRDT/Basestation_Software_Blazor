## Drive Status Component

Displays current drawn by the VESC motor controllers and motors, motor speed as a percentage of maximum, and hardware fault codes.

- **VESC Current [A]:** Current drawn by the motor controllers.
- **Motor Current [A]:** Current drawn by the motors.
- **Speed [%]:** Motor speed as a percentage of maximum.
- **Fault Codes:** Fault status reported by the motor controllers.

The motor labels are **FL/ML/BL** (forward, middle, and back wheels on the left) and **FR/MR/BR** (forward, middle, and back wheels on the right).

| Fault code | Meaning |
| --- | --- |
| `NONE` | Normal operation; no errors detected. |
| `OVER_VOLTAGE` | Voltage exceeded the safe maximum, possibly due to regenerative braking on a fully charged battery. |
| `UNDER_VOLTAGE` | Voltage fell below the configured cutoff. |
| `DRV` | Severe gate-driver hardware fault, potentially caused by desynchronization, shorted phase wires, or a damaged chip. |
| `ABS_OVER_CURRENT` | Absolute current limit exceeded; hardware immediately shuts down the motor. |
| `OVER_TEMP_FET` | MOSFET temperature exceeded its safe threshold; the VESC may throttle before shutting down. |
| `OVER_TEMP_MOTOR` | Motor temperature exceeded its configured safe limit, causing output to throttle or shut down. |
| `GATE_DRIVER_OVER_VOLTAGE` | Excessive voltage detected on the gate-driver power rails. |
| `GATE_DRIVER_UNDER_VOLTAGE` | Insufficient gate-driver voltage to switch the MOSFETs cleanly. |
| `MCU_UNDER_VOLTAGE` | Voltage powering the MCU dropped below an acceptable level. |
| `BOOTING_FROM_WATCHDOG_RESET` | The MCU became unresponsive and the hardware watchdog forced a reboot. |
| `ENCODER_SPI` | Communication failure with an external magnetic encoder over SPI. |
| `ENCODER_SINCOS_BELOW_MIN_AMPLITUDE` | Sin/Cos encoder signal is too weak. |
| `ENCODER_SINCOS_ABOVE_MAX_AMPLITUDE` | Sin/Cos encoder signal is too strong or distorted. |
| `FLASH_CORRUPTION` | Corrupted checksum data was found in general configuration storage. |
| `HIGH_OFFSET_CURRENT_SENSOR_1`–`3` | Current-sensor offset was unexpectedly high during startup calibration. |
| `UNBALANCED_CURRENTS` | Phase-current measurements do not sum to zero as expected. |
| `BRK` | Brake fault, generally associated with braking hardware or its limits. |
| `RESOLVER_LOT` | Resolver lost tracking of the motor's position. |
| `RESOLVER_DOS` | Resolver signal degradation. |
| `RESOLVER_LOS` | Resolver signal was lost, such as from a disconnected sensor wire. |
| `FLASH_CORRUPTION_APP_CFG` | Corrupted checksum data was found in application configuration storage. |
| `FLASH_CORRUPTION_MC_CFG` | Corrupted checksum data was found in motor-controller configuration storage. |
| `ENCODER_NO_MAGNET` | The magnetic encoder cannot detect the target magnet on the motor shaft. |
| `ENCODER_MAGNET_TOO_STRONG` | The target magnet is too close to the encoder and saturates it. |
| `PHASE_FILTER` | Phase-voltage filters detected anomalies or noise. |
