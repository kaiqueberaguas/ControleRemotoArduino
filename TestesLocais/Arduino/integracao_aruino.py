import serial
import time

# Configuração da porta (ajuste para sua COM ou /dev/tty)
porta = 'COM3' 
baud = 9600

def testar_conexao_arduino():
    with serial.Serial(porta, baud, timeout=2) as ser:
        time.sleep(2) # Aguarda o reboot do Arduino
        ser.write(b'0') # Envia o comando de teste
        
        linha = ser.readline().decode('utf-8').strip()
        if "Comando Recebido: 0" in linha:
            print("✅ TESTE PASSOU: Arduino respondeu ao comando de LED")
        else:
            print("❌ TESTE FALHOU: Resposta inesperada ou timeout")

if __name__ == "__main__":
    testar_conexao_arduino()