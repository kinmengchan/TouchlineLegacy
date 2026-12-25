# Foundation decisions

## TL-001 · 25 December 2026

- **Editor and rendering.** Retain the installed Unity 6.7 LTS 6000.7.1f1 and URP 17.7.0. Keep the package lock, Input System, UI Toolkit, Cinemachine, Timeline and Test Framework. Cinemachine and Timeline are available for future sequences. Portrait, Android 10 and iOS 16 remain prototype settings.
- **Shared source.** Preserve the existing assembly name Touchline.Domain for Core. Move PassDrill into Touchline.Simulation while retaining its public namespace and pinned hashes. Use versioned explicit random state for future deterministic draws.
- **One scene list.** Build both mobile players from the ordered enabled scenes. Bootstrap is first. Use asynchronous single-scene navigation for placeholders. Decide the lifetime of the shared match host before implementing real transitions.
- **Scope.** Use original UI Toolkit geometry. Defer Addressables, SQLite, character models and persistence until their features require them. No extra third-party dependencies.
- **Delivery.** Keep TL01 as the original replay milestone and TL-001 as this subsequent foundation ticket. Record the tested preview in docs. Ignore generated players, IDE files, build caches and logs. Use a separate local feature branch for each new ticket.
