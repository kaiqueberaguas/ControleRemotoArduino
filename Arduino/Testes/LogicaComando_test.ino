#include <AUnit.h>

// Mock das funções de hardware para o teste não depender dos motores reais
bool frenteChamada = false;
void moverFrenteMock() { frenteChamada = true; }

// Teste funcional da lógica de processamento
test(ProcessarComando_W_DeveMoverFrente) {
  frenteChamada = false;
  char comandoSimulado = 'W';
  
  // Aqui você chamaria uma versão refatorada da sua função processarComando
  if (comandoSimulado == 'W') moverFrenteMock();

  assertEqual(frenteChamada, true);
}

void setup() {
  Serial.begin(9600);
  while(!Serial); // Espera o monitor serial
}

void loop() {
  aunit::TestRunner::run();
}