## Packet Tester Component

Sends multiple RoveComm packets as a timed routine defined in a text input.

![](images/PacketTester.png)

1. Help menu that describes the expected format for each routine line.
2. Text input where each line defines a packet using `PostDelay BoardName CommandName [Data ...]`.
3. Start and stop buttons. A routine runs once and does not loop, but can be stopped while it is running.
4. **Override IP:** Sends all packets to the specified IP address and port instead of selecting the destination based on the board name.
5. **Port:** Port used with the override IP.
6. **Use TCP:** Sends packets over TCP when enabled. The guide notes that TCP is not yet implemented in RoveComm C#.
