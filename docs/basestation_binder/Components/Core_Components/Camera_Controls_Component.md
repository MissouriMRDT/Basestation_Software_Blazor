## Camera Controls Component

Configures how camera feeds are generated and processed.

![](images/CameraControls.png)

1. Buttons for selecting each camera.
2. Resource usage for each Raspberry Pi, including CPU-core usage, RAM, disk space, and temperature.
3. Button for taking a panorama. It currently takes several photos without stitching them together and is described as unreliable.
4. Dropdown for selecting a camera name. This also updates the name in Camera Arguments.
5. Dropdown for selecting the camera type.
6. Dropdown for selecting the encoding format (MJPEG or YUYV422).
7. Dropdown for selecting the resolution.
8. Dropdown for selecting the device FPS (the frame rate received from the camera hardware). Available values depend on the camera type, encoding, and resolution:

   | Resolution | Normal 4K AF (MJPEG) | Normal 4K AF (YUYV422) | Arm Base USB HD (MJPEG) | Arm Base USB HD (YUYV422) | Microscope USB 2.0 (YUYV422) |
   | --- | --- | --- | --- | --- | --- |
   | 3840x2160 | 5-30 | 1 | — | — | — |
   | 3840x2880 | 5-15 | 1 | — | — | — |
   | 3264x2448 | 5-15 | 1 | — | — | — |
   | 2592x1944 | 5-30 | 1 | 15 | 2 | — |
   | 2048x1536 | 5-30 | 3 | 15 | 2 | — |
   | 1600x1200 | 5-30 | 5 | — | — | 5 |
   | 1920x1080 | 5-30 | 5 | 30 | 6 | — |
   | 1280x960 | 5-30 | 5 | 30 | 30 | 5, 9 |
   | 1280x720 | 5-30 | 10 | 30 | 30 | — |
   | 800x600 | 5-30 | 20 | — | — | 5-20 |
   | 640x480 | 5-30 | 5-30 | 30 | 30 | 5-30 |
   | 320x240 | — | — | 30 | 30 | — |

9. Dropdown for selecting filter FPS. This can further limit the frame rate to conserve network bandwidth; available values depend on hardware.
10. Dropdown for selecting stream bitrate. Higher bitrates provide clearer images but use more bandwidth; lower bitrates conserve bandwidth at the cost of image quality.
11. Toggle for displaying a waveform graph of the video's color components beside the original video.
12. Toggle for enabling cropping.
13. Slider for horizontal cropping, enabled by item 12.
14. Slider for vertical cropping, enabled by item 12.
15. Slider for zoom, enabled by item 12.
