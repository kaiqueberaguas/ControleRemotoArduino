# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build
dotnet build
dotnet build -c Release

# Run tests
dotnet test
dotnet test --verbosity detailed

# Run a single test class
dotnet test --filter "FullyQualifiedName~ServicoControleCarrinhoTests"

# Run the MAUI app (Windows)
dotnet run --project Carrinho
```

## Architecture

This is a .NET MAUI application for controlling an Arduino-based robot car via Bluetooth/serial communication. It follows Clean Architecture with three projects:

### Projects

- **Carrinho** — MAUI presentation layer. Contains XAML views, `ControleViewModel`, and platform-specific service implementations. Targets Android, iOS, macCatalyst, and Windows.
- **Carrinho.Core** — Pure `.net10.0` library with business logic (`ServicoControleCarrinho`), domain model (`ComandoCarrinho` enum), and interfaces (`IServicoBluetooth`, `IServicoControleCarrinho`). No MAUI dependencies.
- **Carrinho.Tests** — XUnit test project targeting `Carrinho.Core` only.

**Dependency graph:** `Carrinho` → `Carrinho.Core` ← `Carrinho.Tests`

### Key flows

- **Command dispatch:** UI input (button click or keypress) → `ControleViewModel` → `IServicoControleCarrinho` → `IServicoBluetooth` → serial port (COM3, 9600 baud).
- **Commands** are defined as a `ComandoCarrinho` enum whose underlying `char` values are sent directly to the Arduino (W/A/S/D/X for movement/stop, K for connection test).
- **Platform-specific Bluetooth:** Only `Carrinho/Platforms/Windows/Servicos/ServicoBluetooothWindows.cs` is implemented; other platforms are stubs.
- **DI wiring:** `MauiProgram.cs` calls `InjecaoDependenciaExtensions`, which registers services. The Windows Bluetooth implementation is registered via `BluetoothServiceExtensions`.

### Testing approach

Tests live in `Carrinho.Tests` and use `ServicoBluetooothMock` (in `Mocks/`) to simulate the hardware. All real hardware-dependent code is behind `IServicoBluetooth`, so business logic is fully testable without a device.
