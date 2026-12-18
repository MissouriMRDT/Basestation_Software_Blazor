## Autonomy Drive Power Component

Contains autonomy configuration for traversal and autonomous or manual drive control.

![](images/AutoDrivePower.png)

- **Max Speed:** Sets autonomy's drive speed as a percentage of the rover's maximum speed.
- **Min Traversal Score:** Sets a 0–100% threshold for LiDAR cost-map terrain cells. Terrain below the threshold is treated as an impassable obstacle and excluded from path planning.
- **Beta Bias:** Weights distance against terrain difficulty in the A* path planner. Higher values favor wider, smoother detours; lower values favor shorter, more direct paths.
- **Teleop Watchdog:** Configures the Core/Drive board's timeout for receiving operator drive commands. The motors stop if those packets stop arriving.
- **Autonomy Watchdog:** Configures the Core/Drive board to expect drive commands from the Jetson. The motors cut power if autonomy stops publishing commands.
