# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Comandos

Todos os comandos .NET devem ser executados a partir da pasta `Dotnet/` ou passando o caminho da solução explicitamente.

```bash
# Build
dotnet build Dotnet/ControleArduino.sln
dotnet build Dotnet/ControleArduino.sln -c Release

# Rodar testes
dotnet test Dotnet/ControleArduino.sln
dotnet test Dotnet/ControleArduino.sln --verbosity detailed

# Rodar uma classe de teste específica
dotnet test Dotnet/ControleArduino.sln --filter "FullyQualifiedName~ServicoControleCarrinhoTests"

# Rodar o app MAUI (Windows)
dotnet run --project Dotnet/Carrinho
```

O firmware Arduino (`Arduino/Carrinho/Carrinho.ino`) é gravado via Arduino IDE — não há pipeline de build via CLI configurado.

## Convenção de linguagem

Todos os identificadores do código (variáveis, classes, métodos) devem ser escritos em **português**.

## Arquitetura

O projeto controla um carrinho robô com Arduino Uno via Bluetooth (módulo HC-05). É composto por duas partes independentes:

### Solução .NET (`Dotnet/`)

Três projetos seguindo Clean Architecture:

- **Carrinho.Core** — biblioteca sem dependências de plataforma. Contém o modelo de domínio (`ComandoCarrinho` enum), regras de negócio (`ServicoControleCarrinho`) e as interfaces `IServicoBluetooth` / `IServicoControleCarrinho`.
- **Carrinho** — app MAUI (Android, iOS, macCatalyst, Windows). Contém views XAML, `ControleViewModel` e implementações de `IServicoBluetooth` por plataforma em `Platforms/`. Apenas a implementação Windows (COM3, 9600 baud via `System.IO.Ports`) está funcional; as demais são stubs.
- **Carrinho.Tests** — projeto XUnit que referencia apenas `Carrinho.Core`. Usa `ServicoBluetooothMock` para testar a lógica de negócio sem hardware.

**Grafo de dependências:** `Carrinho` → `Carrinho.Core` ← `Carrinho.Tests`

**Fluxo de um comando:** botão/tecla na UI → `ControleViewModel` → `IServicoControleCarrinho` → `IServicoBluetooth` → escrita na porta serial.

**Comandos** são valores do enum `ComandoCarrinho` cujo `char` subjacente é enviado diretamente ao Arduino: W=Frente, A=Esquerda, S=Ré, D=Direita, X=Parar, K=TestarConexao.

**Wiring de DI:** `MauiProgram.cs` → `InjecaoDependenciaExtensions` → `BluetoothServiceExtensions` (registro condicional por plataforma via diretivas de compilação).

### Firmware Arduino (`Arduino/Carrinho/Carrinho.ino`)

- Hardware: Arduino Uno + ponte H L298N. ENA=9, IN1=8, IN2=7, IN3=5, IN4=4, ENB=3. HC-05 em SoftwareSerial RX=10, TX=11. LED no pino 13.
- **Proibido usar `delay()`** — todo controle de tempo deve usar `millis()`.
- Protocolo: comandos de um único caractere WASD a 9600 baud. Responde com `K` após a sequência de LED do teste de conexão.

### Scripts de teste local (`TestesLocais/`)

Scripts Python que simulam o controlador e validam o firmware via serial/Bluetooth.
