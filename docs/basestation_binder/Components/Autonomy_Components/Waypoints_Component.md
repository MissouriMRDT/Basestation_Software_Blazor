## Waypoints Component

Permits users to create, update, and delete waypoints. Waypoints represent discovered ARUCO tags and items, intermediate destinations, or obstacles.

![](images/Waypoints.png)

1. Toggles for selecting individual waypoints. Selecting one centers the map on it.
2. Fields for waypoint names, which appear on the map.
3. Button for adding a waypoint.
4. Fields for waypoint latitude.
5. Fields for waypoint longitude.
6. Color pickers for waypoint map colors.
7. Fields for waypoint radius. A radius of zero is shown as a dashed circle on the map.
8. Dropdowns for waypoint type:
   - `None`: Empty waypoint.
   - `Tag#`: An ARUCO tag.
   - `ContinuousNavigate`: An intermediate destination.
   - Rock pick, water bottle, or mallet: Items for the rover to find.
   - `Any`: Generic ARUCO tag, item, or obstacle.
9. Image of the associated tag or item, when applicable.
10. Buttons for deleting waypoints.
