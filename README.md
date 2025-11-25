# WLED Multi-Room Visual Orchestrator

This repository hosts a .NET 8 solution that delivers a full-stack desktop application for designing and running synchronized light shows across multiple WLED controllers. The solution is split into:

- `WledOrchestrator.Core` – shared models, persistence, WLED integration, realtime streaming and the timeline rendering engine
- `WledOrchestrator.UI` – a WPF MVVM desktop client that provides discovery, room modeling, and a timeline editor

> **Note:** This workspace cannot build WPF binaries, but all projects target `net8.0-windows` and can be compiled on Windows with the .NET 8 SDK installed.

## Features

- Register any number of WLED instances (hostname/IP, HTTP & realtime ports, RGB/RGBW support, segments, palettes, etc.)
- Persist rooms that model four walls with drag-to-place LED segments (respecting physical dimensions via pixels-per-meter)
- Aggregate room-level controls for power, color sync, and effect sync
- Poll the WLED JSON API for state/segment updates on a configurable interval
- Realtime streaming service with UDP WARLS, DDP and (stubbed) E1.31 backends
- Virtual room canvas mapper that translates 2D placements to per-LED frames
- Timeline editor with tracks, clips, play/pause transport, and realtime playback that streams frames via the selected protocol
- JSON-based persistence stored in `%APPDATA%/WledOrchestrator/config.json`

## Getting Started

1. **Install prerequisites (Windows)**
   - [.NET 8 SDK](https://dotnet.microsoft.com/download)
   - Visual Studio 2022 or `dotnet` CLI

2. **Restore & build**
   ```bash
   dotnet restore WledOrchestrator.sln
   dotnet build WledOrchestrator.sln
   ```

3. **Run the desktop client**
   ```bash
   dotnet run --project src/WledOrchestrator.UI/WledOrchestrator.UI.csproj
   ```

4. **First launch workflow**
   - Add WLED instances on the *Instances* tab
   - Define rooms, wall sizes, and drag LED segments onto the layout canvas
   - Create timelines, add tracks and clips, and start playback to stream realtime frames

## Solution Overview

| Area | Highlights |
| --- | --- |
| Core models | `WledInstance`, `Room`, `RoomSegmentPlacement`, `Timeline`, `TimelineTrack`, `TimelineClip` |
| Persistence | `AppConfigurationStore` (JSON) + storage in `%APPDATA%/WledOrchestrator` |
| WLED integration | `WledApiClient`, `WledPollingService`, `RoomControlService` |
| Realtime | `RoomCanvasMapper`, `RealtimeOutputService`, UDP/DDP/E1.31 protocol implementations |
| Timeline | `TimelineRenderer` (virtual canvas sampling) and `TimelinePlaybackService` (high-precision loop) |
| UI | WPF MVVM with `MainViewModel`, `InstancesViewModel`, `RoomsViewModel`, `TimelineEditorViewModel` and corresponding views |

## Extensibility Ideas

- Improve auto-discovery (MDNS/UPnP) for WLED nodes
- Add richer timeline clips (video decoding, masks, easing curves)
- Tighten realtime protocol conformance (multi-universe E1.31, segmented DDP packets)
- Persist more UI state (window layouts, recent projects) and add undo/redo stacks
- Integrate scripting or preset sequencing for advanced shows

## License

MIT – see `LICENSE` if/when added. Contributions welcome!