# Android-Optimizer

First, install:
[Universal ADB Drivers](https://adb.clockworkmod.com/#)

Optimizes Android apps before they are updated on the Play Store. Developer mode needs to be enabled.

How to Enable USB Debugging on Android (All Brands)

To allow the optimizer to connect and run via ADB, follow these steps on your smartphone:

1. Enable Developer Options

1. Open Settings on your phone and go to About phone (on some devices, tap Software information first).
2. Find Build number and tap it 7 times rapidly until you see the message "You are now a developer!" (enter your PIN/password if asked).
	• Xiaomi / Redmi / POCO: Tap OS version (HyperOS) or MIUI version 7 times.
	• OPPO / Realme / OnePlus: Go to About device → Version and tap Version number 7 times.
	• Vivo / iQOO: Go to About phone → Software information and tap Software version 7 times.

2. Enable USB Debugging

1. Go back to Settings and open Developer options:
	• Google Pixel / Motorola / Nothing / Sony: Settings → System → Developer options.
	• Samsung: Settings → Developer options (at the very bottom).
	• Xiaomi / Redmi / POCO / OPPO / Realme / OnePlus: Settings → Additional settings (or System settings) → Developer options.
2. Find USB debugging and turn it ON, then tap OK to confirm.

3. Brand-Specific Extra Settings (Required for Optimization)

Some manufacturers restrict ADB commands unless you enable an additional security toggle inside Developer options:
• Xiaomi / Redmi / POCO (HyperOS / MIUI): Scroll down and enable USB debugging (Security settings). (Note: Xiaomi requires an active SIM card and being signed into a Xiaomi Account to toggle this on).
• OPPO / Realme / OnePlus (ColorOS / Realme UI / OxygenOS): Scroll to the bottom of Developer options and turn ON Disable permission monitoring.
• Vivo / iQOO (Funtouch OS / OriginOS): Enable USB debugging (Security settings) if available in Developer options.
• Samsung / Google Pixel / Motorola / Asus / Sony: No extra toggles are needed.

4. Connect to PC & Authorize

1. Connect your phone to the PC using a USB data cable (avoid charge-only cables) and keep the screen unlocked.
2. Swipe down the notification shade on your phone, tap the USB notification, and switch the mode from No data transfer / Charging to File Transfer (MTP) (some brands block ADB in charging-only mode).
3. When the "Allow USB debugging?" pop-up appears on your phone screen, check Always allow from this computer and tap Allow.
4. Click Check USB in the program to verify the connection.
