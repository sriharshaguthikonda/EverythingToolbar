# Everything Beta migration — 2026-11-04

Beta is installed and Alpha is uninstalled. Ctrl+Alt+F now prefers the custom EverythingToolbar; native Everything Beta is the fallback. Live toolbar verification remains limited.

## Applied

- Refreshed signed official Everything 1.5.0.1424b x64 at `C:\Program Files\Everything\Everything.exe`. Beta was already installed when this task began.
- Uninstalled Alpha 1.5.0.1396a using its backed-up executable with `-instance 1.5a -uninstall` and the explicit Alpha installation path. Exit 0; Alpha folder and uninstall registration are gone.
- Remaining registrations: Beta, EverythingToolbar 3.5.0.0, EverythingPT3 (PowerToys integration). No other old Everything search application was registered.
- Toolbar `EverythingPath` now points to Beta; absent/empty `InstanceName` uses the unnamed Beta instance. Restarted the custom toolbar after discovering its cached settings had overwritten the earlier external edit. Subsequent readback stayed on Beta.
- Located Ctrl+Alt+F in `C:\Tools\AutoHotkey\mother-autohotkey-script.ahk`. Preserved selection capture, clipboard restoration and no-selection behavior. Prefer installed toolbar, activate and replace its query; native Beta fallback on launch/activation failure. One bounded retry supports the older installed launcher starting in the background.
- Reloaded existing scheduled task `\AutoHotkey Admin Startup\AHK - mother-autohotkey-script`. Key chord unchanged; active Kanata configuration passes it through.
- AHK-only commit `fa89da7` pushed to `origin/codex/startup-v2-migration` in AutoHotKey repository. Unrelated changes preserved. This migration replaced no toolbar source/binaries.

## Backup

`C:\Tools\Search_everything_Levenshtein\backups\everything-beta-20261104-1845` (outside Git): original Alpha/default installations, both Everything AppData folders, toolbar settings/vocabulary/rules, original AHK script, and verified packages in `downloads`. Alpha executable/settings/database backup hashes matched stopped originals. Shared roaming data retained; `-uninstall-user` was not used.

Rollback starts with restoring the original AHK script and reloading its task. The backed-up Alpha executable and data are retained for reinstall/restoration with all relevant instances stopped. Avoid overwriting newer Beta data with old snapshots.

## Validation and limits

- Publisher signatures valid; installer/portable SHA256 matched publisher checksums. Installer SHA256: `CA2B380DA56FBBE4A52332EC451A5C88C36D98C795BE01F6F43730BB6DB86652`.
- Beta IPC reports `1.5.0.1424`; indexed README lookup passed before and after Alpha removal. Native Beta visibly returned the file (1 item). Automatic Everything service runs from Beta path.
- 182/183 indexing-related Alpha INI keys matched Beta; remaining Alpha key was disabled `include_file_content=0`, omitted in Beta. No Alpha custom Bookmarks/Filters/Macros CSVs or installation plugins existed to import.
- AHK `/ErrorStdOut /Validate` exited 0 with empty error/output. File-scoped diff whitespace check passed. Existing scheduled task restarted at 19:38 IST and remained running.
- Custom toolbar exposes an `EverythingToolbar Search` window, but the Windows UI helper rejects it with an app-identity mismatch. Displayed Levenshtein results could not be inspected. Injected Ctrl+Alt+F produced no observable native-query change; live hotkey dispatch and toolbar/fallback query delivery are **not claimed as passed**. Native Beta command/index checks passed independently.
- A fallback probe temporarily renamed the installed launcher and restored it in a finally block. Original launcher path exists; no test rename remains.
- Ornith broad discovery timed out without output; narrowed retry returned AHK processes without accessible paths; subsequent file-scoped run located the shortcut. Z Code readiness failed (`project_token_login_failed`), so a lower Codex worker made the narrow AHK edit, reviewed and validated by the coordinator.

## Sources

- [Official downloads](https://www.voidtools.com/downloads/)
- [Developer migration guide](https://www.voidtools.com/forum/viewtopic.php?p=81831)
- [Install/uninstall options](https://www.voidtools.com/forum/viewtopic.php?t=5673)
- [1.5 command-line options](https://www.voidtools.com/forum/viewtopic.php?t=10479)

[Public-only ChatGPT advisory](https://chatgpt.com/c/6aeb2f03-27f0-83e8-a5a9-208b9881f51b) was checked against developer guidance. No Alpha plugins existed, so Beta has no Alpha plugin-directory dependency.