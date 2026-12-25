# Touchline Legacy

Offline Android and iOS football RPG. [GDD v0.3](Touchline_Legacy_GDD.md) defines design intent. The [engineering brief](docs/Engineering.md) describes how one match drives both views. See [workstation setup](docs/Tools.md), [delivery order](docs/Backlog.md) and [TL01 verification](docs/TL01.md).

Open this directory in Unity Hub with Unity 6.7 LTS **6000.7.1f1**. The Universal 3D scene is an empty build check. Gameplay currently runs as a headless pass regression. The first playable will be the 87th-minute two-on-one plus keeper.

From the repository root with Python 3.10+ and .NET SDK 8, run

```sh
python tests/reference.py
dotnet run --project tests/Headless
```

With the Editor closed and licensed, run

```sh
scripts/unity.sh EditMode
scripts/unity.sh PlayMode
scripts/unity.sh Android
scripts/unity.sh iOS
```

The iOS command exports an Xcode project. Device signing and on-phone checks are separate. No Python interpreter, online service or .NET SDK is required on the phone.
