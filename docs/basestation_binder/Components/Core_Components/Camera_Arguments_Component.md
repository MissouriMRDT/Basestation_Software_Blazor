## Camera Arguments Component

Configures how the Raspberry Pi camera feeds are handled, including settings for individual feeds and image capture. Configurations can be reset to their original defaults.

The guide identifies FFmpeg as the Linux video-processing tool and fswebcam as the Linux image-capture tool. Capturing a still image temporarily pauses that camera's video stream. A RoveComm `TakePicture` packet instructs the Raspberry Pi to capture and locally store the image; its resume-streaming flag is on by default.
