## Autonomy Monitor Component

Monitors the performance of programs (threads) running concurrently in autonomy.

![](images/AutoMonitor.png)

The guide describes these thread names:

- **Not Set:** Default zero-index placeholder in the RoveComm thread enum; it does not perform active work.
- **Main Process:** Coordinates startup, shutdown signals, and periodic system-health and thread telemetry.
- **Main Cam:** Captures RGB frames, depth maps, and 3D point clouds from the main ZED camera.
- **Rear Cam:** Captures rear-camera video for situational awareness and reverse obstacle checking.
- **Tag Detector:** Detects and tracks ArUco markers and secondary PyTorch tag models for gate navigation.
- **Object Detector:** Runs YOLOv8 inference and multi-object tracking for competition items such as mallets, bottles, and picks.
- **State Machine:** Runs autonomy behaviors and commands path planning and motor outputs.
- **RoveCommUDP:** Streams low-latency packets such as motor outputs, pose updates, and telemetry.
- **RoveCommTCP:** Handles reliable commands such as waypoint queueing, mode toggles, and parameter configuration.
