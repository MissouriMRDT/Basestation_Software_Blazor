## Autonomy Controls Component

Enables users to start, stop, and debug autonomous navigation.

![](images/AutoControls.png)

1. Displays the name of the waypoint currently selected in the Waypoints component.
2. Displays an image of the selected waypoint when available. ARUCO-tag waypoints show the tag; object waypoints can show the associated item.
3. Controls for managing autonomous navigation:
   - `Clear Waypoints` clears autonomy's waypoint cache.
   - `Add Position` adds the selected waypoint as a position to drive to.
   - `Add Marker` adds the selected waypoint as an ARUCO tag to visit.
   - `Add Object` adds the selected waypoint as an item to find.
   - `Clear Obstacles` clears the obstacle cache.
   - `Add Obstacle` adds the selected waypoint as an obstacle.
   - `Play` starts autonomous navigation, if autonomy is already running.
   - `Pause` stops autonomous navigation.
