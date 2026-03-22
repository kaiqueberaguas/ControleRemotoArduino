#include <SoftwareSerial.h>

// Definição dos Pinos - Conforme arquivo de orientação
// Motores
const int ENA = 9;
const int IN1 = 8;
const int IN2 = 7;
const int IN3 = 5;
const int IN4 = 4;
const int ENB = 3;

// Bluetooth (HC-05) - RX do HC-05 no 11, TX no 10
SoftwareSerial SerialBluetooth(10, 11); 

// Variáveis de Estado para o LED (Pino 13)
const int pinoLed = 13;
bool ledAceso = false;
unsigned long milisAnteriorLed = 0;
const long intervaloLed = 500; // 500ms para o teste de conexão

void setup() {
  // Configuração dos Pinos dos Motores
  pinMode(ENA, OUTPUT);
  pinMode(IN1, OUTPUT);
  pinMode(IN2, OUTPUT);
  pinMode(IN3, OUTPUT);
  pinMode(IN4, OUTPUT);
  pinMode(ENB, OUTPUT);
  pinMode(pinoLed, OUTPUT);

  // Inicialização das Seriais
  Serial.begin(9600);           // Monitor Serial (Debug)
  SerialBluetooth.begin(9600);  // Comunicação Bluetooth
  
  pararCarrinho();
  Serial.println("Carrinho Pronto - Aguardando Comandos...");
}

void loop() {
  // Verifica se há dados no Bluetooth
  if (SerialBluetooth.available()) {
    char comando = SerialBluetooth.read();
    processarComando(comando);
  }

  // Lógica não bloqueante para o LED (Comando '0')
  gerenciarLedTeste();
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
    case '0': iniciarTesteLed(); break;
    default:  pararCarrinho();  break;
  }
}

// --- Funções de Movimentação ---

void moverFrente() {
  digitalWrite(IN1, HIGH); digitalWrite(IN2, LOW);
  digitalWrite(IN3, HIGH); digitalWrite(IN4, LOW);
  analogWrite(ENA, 200);   analogWrite(ENB, 200); // Velocidade (0-255)
}

void moverRe() {
  digitalWrite(IN1, LOW);  digitalWrite(IN2, HIGH);
  digitalWrite(IN3, LOW);  digitalWrite(IN4, HIGH);
  analogWrite(ENA, 200);   analogWrite(ENB, 200);
}

void virarEsquerda() {
  digitalWrite(IN1, LOW);  digitalWrite(IN2, HIGH);
  digitalWrite(IN3, HIGH); digitalWrite(IN4, LOW);
  analogWrite(ENA, 150);   analogWrite(ENB, 150);
}

void virarDireita() {
  digitalWrite(IN1, HIGH); digitalWrite(IN2, LOW);
  digitalWrite(IN3, LOW);  digitalWrite(IN4, HIGH);
  analogWrite(ENA, 150);   analogWrite(ENB, 150);
}

void pararCarrinho() {
  digitalWrite(IN1, LOW); digitalWrite(IN2, LOW);
  digitalWrite(IN3, LOW); digitalWrite(IN4, LOW);
  analogWrite(ENA, 0);    analogWrite(ENB, 0);
}

// --- Funções de Teste e Auxiliares ---

void iniciarTesteLed() {
  ledAceso = true;
  milisAnteriorLed = millis();
  digitalWrite(pinoLed, HIGH);
}

void gerenciarLedTeste() {
  if (ledAceso && (millis() - milisAnteriorLed >= intervaloLed)) {
    digitalWrite(pinoLed, LOW);
    ledAceso = false;
  }
}