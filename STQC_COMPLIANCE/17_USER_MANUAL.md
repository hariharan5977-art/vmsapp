# User Manual & Operator Guide
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-USR-CO-VMS-17  
**Version:** 1.0  
**Target Audience:** Surveillance Operators, Security Administrators, Facility Managers  

---

### 1. Getting Started & User Authentication

#### 1.1 Logging In
1. Double-click the **COLOR ON VMS** icon on your Windows desktop.
2. The login window will appear.
3. Enter your **Username** and **Password**.
4. Click **Login** or press **Enter**.
   - *Note:* If 5 consecutive incorrect passwords are entered, the system locks the account for 15 minutes to prevent unauthorized access. Contact your System Administrator if your account is locked.

#### 1.2 Changing Your Password
Upon initial login with a temporary password provided by an administrator, you will be prompted to set a new password complying with security standards:
- Minimum 8 characters.
- At least one uppercase letter (`A-Z`), one lowercase letter (`a-z`), one number (`0-9`), and one special character (`@#$%^&*`).

---

### 2. Live Surveillance Monitoring

#### 2.1 Multi-Screen Layout Selection
The bottom layout toolbar allows you to switch between surveillance layouts with a single click:
- **1x1:** Single camera focused view.
- **2x2:** 4 cameras quad view.
- **3x3:** 9 cameras view.
- **4x4:** 16 cameras enterprise view.
- **5x5:** 25 cameras high-density monitoring.
- **32-Channel:** 32 cameras wide area display.

#### 2.2 Assigning Cameras to Live Tiles
1. Expand the **Device Tree** on the left panel to view connected NVRs and cameras.
2. Active cameras display a green icon; offline cameras display a grey icon.
3. Drag any camera node from the tree and drop it into the desired tile on the video grid.
4. The live stream will begin playing within 500 milliseconds.

#### 2.3 Tile Controls and Shortcuts
- **Double-Click Tile:** Toggles the selected camera to full-screen view. Double-click again to restore the grid.
- **Stream Quality Switch:** Right-click a tile to toggle between **Main Stream** (High definition for forensic detail) and **Sub Stream** (Standard definition for bandwidth optimization in multi-tile grids).
- **Snapshot:** Click the camera snapshot icon on the tile toolbar to save an instant high-resolution JPEG image to your `snapshots` folder.
- **Audio Monitoring:** Audio is **MUTED** by default. Click the speaker icon to unmute the camera feed.

---

### 3. PTZ (Pan-Tilt-Zoom) Camera Control

1. Select a camera tile that supports PTZ functionality.
2. Open the **PTZ Control Panel** on the right side of the screen.
3. Use the directional control wheel to Pan (Left/Right) and Tilt (Up/Down).
4. Use the **+** and **-** buttons to control **Zoom**, **Focus**, and **Iris**.
5. **Presets:** Select a preset number from the drop-down and click **Go To** to move the camera to a predefined guard tour position.

---

### 4. Recorded Video Search and Playback

```
+-----------------------------------------------------------------------------+
|                                PLAYBACK WINDOW                              |
|                                                                             |
|  [Select Camera: CAM-01]  [Calendar: 2026-10-15]  [Search Recordings]       |
|                                                                             |
|  +-----------------------------------------------------------------------+  |
|  |                            VIDEO VIEWPORT                             |  |
|  |                                                                       |  |
|  +-----------------------------------------------------------------------+  |
|                                                                             |
|  Timeline: 00:00 -------------------[14:30:00]----------------------- 23:59 |
|            [Continuous: Green]  [Motion: Orange]  [Alarm: Red]              |
|                                                                             |
|  [<< Reverse]  [|| Pause]  [> Play]  [>> 2x/4x/8x]  [[ ] Export Clip]       |
+-----------------------------------------------------------------------------+
```

#### 4.1 Searching Recorded Video
1. Click the **Playback** tab in the main navigation menu.
2. Select the target camera channel from the left panel.
3. Select the date from the calendar picker.
   - *Note:* The date remains locked to your chosen search date and does not reset to today when querying.
4. Click **Search**. The horizontal 24-hour timeline bar will populate with color-coded recording blocks:
   - **Green:** Continuous 24/7 scheduled recording.
   - **Orange:** Motion detection triggered recording.
   - **Red:** Sensor / Alarm input recording.

#### 4.2 Timeline Navigation & Seeking
- Click anywhere along the 24-hour horizontal bar to jump directly to that time.
- Use the timeline zoom slider to expand the scale from 24 Hours down to 1 Hour or 10 Minutes for frame-accurate forensic review.
- Use the playback control buttons to Play, Pause, Step Forward by single frame, or speed up playback (2x, 4x, 8x, 16x).

---

### 5. Video Clip Export & Chain of Custody

1. On the playback timeline, click the **Set Start Marker** `[` button at the beginning of the desired incident clip.
2. Click the **Set End Marker** `]` button at the conclusion of the clip.
3. Click the **Export** button.
4. Choose the destination folder and click **Save As MP4**.
5. The system exports the clip in standard MP4 format and automatically generates an accompanying `.sha256` integrity manifest to ensure non-repudiation and evidence validity in legal proceedings.

