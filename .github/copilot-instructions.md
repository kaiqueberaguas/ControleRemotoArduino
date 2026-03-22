# Diretrizes do Projeto: Carrinho (Arduino & .NET MAUI)

## 📝 Resumo do Projeto
O projeto consiste em controlar um carrinho artesanal construído com Arduino Uno e Motores DC. O controle é realizado remotamente através de uma conexão Bluetooth (módulo HC-05) por meio de um aplicativo mobile e desktop desenvolvido em .NET MAUI.

## 📂 Estrutura de Pastas e Projetos
- **.github/**: Configurações de esteira CI/CD e este arquivo de instruções.
- **Dotnet/**: Solução `Carrinho.sln` contendo três projetos principais:
  - `Carrinho.Core` (Class Library): Contém as Interfaces, Models e as Services (Regras de Negócio/Application Layer). É agnóstico de plataforma.
  - `Carrinho` (MAUI App): Contém as Views (UI), ViewModels e as implementações nativas de infraestrutura (Bluetooth Android/Windows).
  - `Carrinho.Testes` (xUnit): Projeto de testes funcionais que referencia exclusivamente o `Carrinho.Core`.
- **Arduino/**: Firmware do microcontrolador (Projeto `Carrinho.ino`).
- **TestesLocais/**: Scripts de teste automatizado (Python) e validações de hardware.
- **Documentacao/**: Esquemas eletrônicos, diagramas de blocos e manuais.

## 🏛 Arquitetura e Princípios (.NET)
- **Fluxo de Dependência (Estilo REST):** A camada de apresentação no projeto MAUI (Views/ViewModels) deve ser "burra" e delegar operações para as Services injetadas que residem no `Carrinho.Core`.
- **Inversão de Controle (IoC):** A interface abstrata `IServicoBluetooth` vive no `Carrinho.Core`. O projeto MAUI implementa essa interface (acessando o hardware nativo) e a injeta no contêiner de dependências para ser usada pelas Services do Core.
- **Linguagem:** Todo o código (variáveis, classes, métodos) deve ser em **Português**.
- **Testes:** Toda funcionalidade da Service no Core deve possuir um teste no projeto `Carrinho.Testes`, utilizando mocks para a interface de Bluetooth.

## 🛠 Hardware e Protocolo (Arduino)
- **Microcontrolador:** Arduino Uno + Ponte H L298N.
- **Pinos:** - Motores: ENA=9, IN1=8, IN2=7, IN3=5, IN4=4, ENB=3.
  - Bluetooth (HC-05): RX=10, TX=11.
- **Protocolo WASD:** W=Frente, S=Ré, A=Esquerda, D=Direita, X=Parar, 0=Teste LED (Pino 13).
- **Regra:** Proibido o uso de `delay()`. Todo controle de tempo deve ser via `millis()`.

## 🧪 Qualidade e Testes Locais
- **Scripts Python:** Localizados em `TestesLocais/`, responsáveis por simular a controladora e validar o firmware via Serial/Bluetooth.
- **CI/CD:** O workflow deve validar o build da solução Dotnet e rodar os testes unitários/funcionais automaticamente.