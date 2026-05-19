#include <SoftwareSerial.h>

// Definição dos Pinos - Conforme arquivo de orientação
// Motores (L298N)
const int pinoVelocidadeMotorA = 9; // Antigo ENA
const int pinoDirecao1MotorA = 8;   // Antigo IN1
const int pinoDirecao2MotorA = 7;   // Antigo IN2

const int pinoDirecao1MotorB = 5;   // Antigo IN3
const int pinoDirecao2MotorB = 4;   // Antigo IN4
const int pinoVelocidadeMotorB = 3; // Antigo ENB

// Bluetooth (HC-05) - RX do HC-05 no 11, TX no 10
SoftwareSerial SerialBluetooth(10, 11); 

// Variáveis de Estado para o LED (Pino 13)
const int pinoLedConfirmacao = 13;
unsigned long tempoInicioLed = 0;
bool ledAtivo = false;

void setup() {
  // Configuração dos Pinos dos Motores
  pinMode(pinoVelocidadeMotorA, OUTPUT);
  pinMode(pinoDirecao1MotorA, OUTPUT);
  pinMode(pinoDirecao2MotorA, OUTPUT);
  
  pinMode(pinoDirecao1MotorB, OUTPUT);
  pinMode(pinoDirecao2MotorB, OUTPUT);
  pinMode(pinoVelocidadeMotorB, OUTPUT);
  
  pinMode(pinoLedConfirmacao, OUTPUT);

  // Inicialização das Seriais
  Serial.begin(9600);           // Monitor Serial (Debug)
  SerialBluetooth.begin(9600);  // Comunicação Bluetooth
  
  pararCarrinho();
  Serial.println("Carrinho Pronto - Aguardando Comandos...");
}

void loop() {
  if (ledAtivo && millis() - tempoInicioLed >= 2000) {
    digitalWrite(pinoLedConfirmacao, LOW);
    ledAtivo = false;
  }

  if (SerialBluetooth.available()) {
    char comando = SerialBluetooth.read();
    processarComando(comando);
  }
}

void processarComando(char c) {
  Serial.print("Comando Recebido: ");
  Serial.println(c);

  switch (c) {
    case 'W': moverFrente();    break;
    case 'S': moverRe();        break;
    case 'A': virarEsquerda();  break;
    case 'D': virarDireita();   break;
    case 'X': pararCarrinho();  break;
    case 'K': iniciarTesteLed(); break;
    default:  pararCarrinho();  break;
  }
}

// --- Funções de Movimentação ---

void moverFrente() {
  digitalWrite(pinoDirecao1MotorA, HIGH); digitalWrite(pinoDirecao2MotorA, LOW);
  digitalWrite(pinoDirecao1MotorB, HIGH); digitalWrite(pinoDirecao2MotorB, LOW);
  analogWrite(pinoVelocidadeMotorA, 200); analogWrite(pinoVelocidadeMotorB, 200); // Velocidade (0-255)
}

void moverRe() {
  digitalWrite(pinoDirecao1MotorA, LOW);  digitalWrite(pinoDirecao2MotorA, HIGH);
  digitalWrite(pinoDirecao1MotorB, LOW);  digitalWrite(pinoDirecao2MotorB, HIGH);
  analogWrite(pinoVelocidadeMotorA, 200); analogWrite(pinoVelocidadeMotorB, 200);
}

void virarEsquerda() {
  digitalWrite(pinoDirecao1MotorA, LOW);  digitalWrite(pinoDirecao2MotorA, HIGH);
  digitalWrite(pinoDirecao1MotorB, HIGH); digitalWrite(pinoDirecao2MotorB, LOW);
  analogWrite(pinoVelocidadeMotorA, 150); analogWrite(pinoVelocidadeMotorB, 150);
}

void virarDireita() {
  digitalWrite(pinoDirecao1MotorA, HIGH); digitalWrite(pinoDirecao2MotorA, LOW);
  digitalWrite(pinoDirecao1MotorB, LOW);  digitalWrite(pinoDirecao2MotorB, HIGH);
  analogWrite(pinoVelocidadeMotorA, 150); analogWrite(pinoVelocidadeMotorB, 150);
}

void pararCarrinho() {
  digitalWrite(pinoDirecao1MotorA, LOW); digitalWrite(pinoDirecao2MotorA, LOW);
  digitalWrite(pinoDirecao1MotorB, LOW); digitalWrite(pinoDirecao2MotorB, LOW);
  analogWrite(pinoVelocidadeMotorA, 0);  analogWrite(pinoVelocidadeMotorB, 0);
}

// --- Funções de Teste e Auxiliares ---

void iniciarTesteLed() {
  digitalWrite(pinoLedConfirmacao, HIGH);
  enviarRespostaBluetooth('K');
  tempoInicioLed = millis();
  ledAtivo = true;
}

void enviarRespostaBluetooth(char resposta) {
  SerialBluetooth.print(resposta);
  SerialBluetooth.print('\n');
}
