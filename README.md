# Android Optimizer 3.0

A Windows desktop tool for checking Android devices and compiling eligible apps over ADB. No root required. The interface is available in Ukrainian and English.

[Українська](#українська) · [English](#english) · [Changelog](CHANGELOG.md) · [GitHub Releases](https://github.com/mortalmad92/Android-Optimizer-2.3/releases)

**Windows 10/11 x64 · .NET Framework 4.8 · USB or wireless ADB**

| Download | Use |
| --- | --- |
| [AndroidOptimizer3.exe](https://github.com/mortalmad92/Android-Optimizer-2.3/releases/download/v3.0.0/AndroidOptimizer3.exe) | Regular mode with per-user settings |
| [Portable ZIP](https://github.com/mortalmad92/Android-Optimizer-2.3/releases/download/v3.0.0/AndroidOptimizer-3.0-portable.zip) | Run the EXE directly or extract the portable ZIP to a writable folder. Keep portable.flag beside the EXE. |
| [SHA256SUMS.txt](SHA256SUMS.txt) | Compare the file hash with the entry for your download. |

The repository retains its original name for compatibility with update checks. The application version is 3.0.0.

## What the app does

- Checks battery and storage information, charts CPU and memory use, and shows supported Android game modes.
- Offers a profile-guided compilation pass. The first pass considers all eligible apps, subsequent passes compare package versions.
- Saves local reports and limited restore data for DNS, supported game modes and selected optional apps.
- Checks for updates on request. Downloads ADB only when you choose to install it.

## USB debugging

Open **Settings → About phone** or **About tablet**. On many devices, tap **Build number** seven times. On Xiaomi, Redmi and POCO, look for **OS version** or **MIUI version**. Samsung may place Build number under **Software information**. Confirm your device PIN if prompted.

Search Settings for **Developer options**, enable **USB debugging** and connect a data-capable USB cable. Approve only a trusted computer. If the PC does not detect the device, check the cable and the [Windows USB driver](https://developer.android.com/studio/run/oem-usb). Some manufacturers restrict individual ADB commands. Leave unavailable actions disabled.

## Українська

Програма для Windows 10/11 x64 з .NET Framework 4.8. Для звичайного режиму завантажте AndroidOptimizer3.exe. Для портативного режиму виберіть ZIP. Розпакуйте ZIP у папку з правом запису. Файл portable.flag поруч із EXE перемикає програму на папку Data поряд із програмою. Не передавайте іншим людям свою папку Data.

1. Запустіть AndroidOptimizer3.exe. Якщо ADB немає, відкрийте «Підключення», ознайомтеся з умовами Android SDK і натисніть «Встановити ADB». Програма отримує Platform-Tools 37.0.4 з Google й перевіряє SHA-256. Для деяких моделей Windows потребує USB-драйвера виробника.
2. На пристрої відкрийте параметри розробника, увімкніть налагодження через USB і підтвердьте доступ з довіреного ПК. Підключайте один пристрій. Для Wi-Fi на сумісних пристроях Android 11+ використовуйте окремо порт сполучення і порт підключення, вказані в меню бездротового налагодження. Потрібен сучасний ADB.
3. Виберіть «Перевірити пристрій». Огляд сам не змінює налаштування. Показники залежать від пристрою. Риска означає, що даних немає.
4. За потреби натисніть «Оптимізувати застосунки». Залишайте пристрій підключеним. Перший запуск 3.0 перевірить усі придатні пакети, наступні враховують код версії й прошивку. Режим speed пропускається. Відсутність зміни режиму після успішної команди є можливим результатом. Приріст швидкості не гарантований. Зупинка відбувається після поточної команди.
5. У розділі «Історія й відновлення» збережіть звіт або створіть локальний знімок. Після роботи вимкніть налагодження, якщо воно вже не потрібне.

### Обмеження

- Програма не потребує root. Немає команд розблокування завантажувача, прошивки, видалення пакетів чи очищення даних. Вибір файлів для очищення залишається на пристрої.
- Відновлення в програмі стосується лише змін DNS, ігрових режимів і стану дозволених додаткових програм, які зроблено через цю версію на тому самому пристрої та збірці. Це локальні копії параметрів, а не повна копія телефона. ART сам керує байткодом. Якщо змінено прошивку або втрачено зв'язок, перевірте значення на пристрої вручну.
- Для DNS користуйтеся USB. AdGuard отримуватиме доменні запити. Якщо зв'язок зник, поверніть попередній приватний DNS у налаштуваннях Android. Не вимикайте програми, якими користуєтеся. Для ручного повернення відкрийте системний список програм і ввімкніть потрібну.
- Частота UI FPS рахує лише кадри Android UI. Деякі ігри рендерять їх інакше. Ознаки SDK та дозволи AppOps можуть бути неповними. Сумісність з усіма моделями не перевірена.
- Локальна історія містить версії програм і назви пакетів. Перегляньте звіт перед надсиланням. Перевірка GitHub відбувається кнопкою й не встановлює код. На ПК зі звичайною версією файли зберігаються у %LOCALAPPDATA%\Android Optimizer\3.

## English

Windows 10/11 x64, .NET Framework 4.8. Run the EXE directly or extract the portable ZIP to a writable folder. The portable.flag file selects a local Data folder. Do not redistribute personal data folders. Select English under Налаштування.

1. Run AndroidOptimizer3.exe. Use Connection to install verified Google Platform-Tools if needed. Review the SDK terms first. USB drivers are separate.
2. Enable USB debugging, connect one device, approve your PC and scan. Android 11+ wireless debugging uses separate pairing and connection ports on a trusted local network. Switch debugging off when done.
3. Optimize apps starts a speed-profile pass. Keep the device connected. Existing speed packages are skipped. Later passes compare package versions. Stop finishes the current command. A successful command does not guarantee faster apps.
4. History stores reports locally. Restore applies to optional app states, DNS and game modes changed here on the same device and build. Snapshots exclude personal data and compiled code. There is no complete phone rollback. Use Android settings if the connection fails. AdGuard receives DNS queries. Storage cleanup requires confirmation on Android.
5. UI FPS, battery wear estimates, permission and SDK indicators have limited coverage. No root, firmware flashing or automatic file deletion. Update checks are manual.

## Build and test

Run .\build.ps1 from Windows PowerShell in the source directory with .NET Framework 4.8. Start AndroidOptimizer3.exe --test from a writable project directory to run simulated change and recovery tests and, if attached, read-only device checks. Test files and screenshots remain local. Never publish testdata, device reports or private logs.

[Google Platform-Tools](https://developer.android.com/tools/releases/platform-tools) · [ADB](https://developer.android.com/tools/adb) · [ART](https://source.android.com/docs/core/runtime/configure) · [AdGuard DNS](https://adguard-dns.io/en/public-dns.html)

