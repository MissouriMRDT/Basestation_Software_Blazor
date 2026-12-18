## Logger Component

Provides a general-purpose log of RoveComm packets and messages from Basestation components. It can be used to inspect and debug application behavior.

![](images/Logger.png)

- **Rows to save:** Sets the number of rows included when logs are exported.
- **Filters:** Filter or fuzzy-search by message content, source, timestamp, channel, level, and data type.
- **Export:** Exports all logs to CSV.
- **Clear:** Clears all logs.
- **Auto Export:** Exports logs automatically when the configured log count is reached.
- **Auto Export Size:** Sets the minimum number of logs before automatic export. The guide notes that this feature is currently broken in some cases.
- **Manual Export/Clear Range:** Sets the range of logs to export or clear manually.
- **Auto Scroll:** Keeps the newest logs visible when enabled.
- **Page Size:** Sets the number of logs displayed per page.
