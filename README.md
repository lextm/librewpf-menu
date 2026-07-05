# LibreWPF Menu Popup Repro

This is a minimal repro for a LibreWPF/ProGPU WPF menu popup issue.

Expected behavior:

- The top menu bar appears.
- The File submenu opens automatically after startup.
- The File submenu visually shows `_New`, `_Open`, and `_Close`.

Observed bug:

- `MenuItem.IsSubmenuOpen` becomes `true`.
- The File menu has child items.
- The template `Popup` exists and is logically open.
- The submenu items are not visually displayed.

Run:

```bash
./launch.sh
```

The app logs menu and popup state to stdout every 500 ms.
