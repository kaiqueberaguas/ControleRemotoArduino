using Carrinho.Core.Interfaces;
using Carrinho.Core.Modelos;

namespace Carrinho.Core.Servicos;

public class ServicoControleCarrinho : IServicoControleCarrinho
{
    private readonly IServicoBluetooth _servicoBluetooth;

    public ServicoControleCarrinho(IServicoBluetooth servicoBluetooth)
    {
        _servicoBluetooth = servicoBluetooth ?? throw new ArgumentNullException(nameof(servicoBluetooth));
    }

    public async Task ConectarAsync(string nomeDispositivo)
    {
        await _servicoBluetooth.ConectarAsync(nomeDispositivo);
    }

    public async Task MoverFrenteAsync()
    {
        await EnviarComandoAsync(ComandoCarrinho.Frente);
    }

    public async Task MoverEsquerdaAsync()
    {
        await EnviarComandoAsync(ComandoCarrinho.Esquerda);
    }

    public async Task MoverReAsync()
    {
        await EnviarComandoAsync(ComandoCarrinho.Re);
    }

    public async Task MoverDireitaAsync()
    {
        await EnviarComandoAsync(ComandoCarrinho.Direita);
    }

    public async Task PararAsync()
    {
        await EnviarComandoAsync(ComandoCarrinho.Parar);
    }

    public async Task<bool> TestarConexaoAsync()
    {
        if (!_servicoBluetooth.IsConectado)
        {
            return false;
        }

        try
        {
            // Envia "K" para o Arduino
            await _servicoBluetooth.EnviarComandoAsync("K");
            
            // Aguarda a resposta "K" do Arduino (que piscou o LED)
            // Com timeout de 2 segundos
            var inicio = DateTime.Now;
            var timeout = TimeSpan.FromSeconds(2);
            
            while (DateTime.Now - inicio < timeout)
            {
                var resposta = await _servicoBluetooth.ReceberDadosAsync();
                
                if (resposta == "K")
                {
                    return true;
                }
                
                // Pequeno delay para não sobrecarregar a porta
                await Task.Delay(50);
            }
            
            // Se não recebeu resposta "K" em tempo, considera falha
            return false;
        }
        catch
        {
            return false;
        }
    }

    private async Task EnviarComandoAsync(ComandoCarrinho comando)
    {
        if (!_servicoBluetooth.IsConectado)
        {
            throw new InvalidOperationException("Bluetooth não está conectado");
        }

        var comandoString = ((char)comando).ToString();
        await _servicoBluetooth.EnviarComandoAsync(comandoString);
    }
}
