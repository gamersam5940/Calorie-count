# Calorie Count

A lightweight, 100% offline Android app built with **.NET MAUI (.NET 11)** to track daily calorie and protein intake without accounts, ads, or subscriptions. Designed with a clean Stock Android (Material Design 3) dark interface and pre-seeded with common Indian foods.

## Features
- **Daily Macro Dashboard:** Track today's calories and protein with live progress bars against customizable daily goals.
- **Day-Wise Grouped Logs:** Automatically groups meal entries by date (Today, Yesterday, and previous days) with timestamps and daily totals.
- **Quick-Add Saved Foods:** Tap any saved food and enter a custom quantity—pieces (`pc`) or exact weight (`g`, e.g., `123g`)—to auto-calculate and log calories and protein in real time.
- **10 Pre-Added Indian Foods:** Ready out of the box on first launch with Boiled Egg, Banana, Wheat Roti, Cooked Rice, Paneer, Cooked Dal, Chicken Breast, Soya Chunks, Curd/Dahi, and Oats.
- **Stock Android (Material 3) Dark UI:** Layered dark tonal surfaces, custom vector app logo and icons, an extended floating action button (`+ Add entry`), and slide-up bottom sheets.
- **Built-In Settings Guide:** Easily update daily targets, add or remove custom foods, and reference the built-in guide for setting up per-piece vs. per-gram items.
- **100% Offline Storage:** All meals and custom foods are stored locally on-device using SQLite.

## Download & Install (Android)
1. Go to the **[Releases](../../releases)** section of this repository.
2. Download the latest **`CalorieCount-v1.0.apk`** on your Android phone (Android 7.0+ / API 24+).
3. Tap the downloaded APK and allow **Install unknown apps** if prompted.

## Tech Stack
- **Framework:** .NET 11.0 (.NET MAUI) — C# & XAML
- **Architecture:** MVVM (`CommunityToolkit.Mvvm`)
- **Database:** Local SQLite (`sqlite-net-pcl`)
- **UI:** Stock Android Material 3 Dark Theme

## Build from Source
### Prerequisites
- Visual Studio with the **.NET Multi-platform App UI development** workload
- **.NET 11 SDK**
- An Android Emulator or physical Android device (API 24+) with USB Debugging enabled

### Steps
1. Clone the repository:
   ```bash
   git clone [https://github.com/](https://github.com/)gamersam5940/Calorie-count.git
