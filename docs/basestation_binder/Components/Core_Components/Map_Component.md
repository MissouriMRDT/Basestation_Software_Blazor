## Map Component

Shows the current position and heading of the rover and drone, paths taken, and waypoints. Satellite and LiDAR imagery can be downloaded and stored in a database for competition.

![](images/Map.png)

1. Button for centering the map on the rover.
2. Button for centering the map on the drone.
3. Toggle for choosing satellite or LiDAR imagery.
4. Button for downloading selected tiles.
5. Icon showing the rover's position and heading.
6. Icon showing the drone's position and heading.
7. Example waypoint. Selecting it on the map or in Waypoints centers the map on it.
8. Waypoint examples: ARUCO tags, competition items, and empty, intermediate, or generic waypoints.
9. Popup shown after right-clicking:
   - `Add Waypoint` adds an empty waypoint. The guide notes that waypoints can only be modified or removed in the Waypoints component.
   - `Download Tile(s)` queues selected tiles for download.
   - `Select Multiple` selects a region of tiles to download.
   - Copy options place latitude/longitude in degrees, degrees and minutes, or degrees/minutes/seconds on the clipboard.
   - Other options copy the current zoom level or tile URL.
10. Options for showing satellite or LiDAR imagery and toggles for waypoints, tags, rover, drone, planned path, and rover path.
