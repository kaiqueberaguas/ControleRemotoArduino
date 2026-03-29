using Carrinho.Core.Interfaces;

namespace Carrinho.Tests.Mocks;

public class ServicoBluetooothMock : IServicoBluetooth
{
    public bool IsConectado { get; set; } = true;
    public List<string> ComandosEnviados { get; } = new();
    public Exception? ErroParaLancar { get; set; }
    public string? RespostaPendente { get; set; }

    public Task ConectarAsync(string nomeDispositivo)
    {
        if (ErroParaLancar != null)
            throw ErroParaLancar;

        IsConectado = true;
        return Task.CompletedTask;
    }

    public Task DesconectarAsync()
    {
        IsConectado = false;
        return Task.CompletedTask;
    }

    public Task EnviarComandoAsync(string comando)
    {
        if (ErroParaLancar != null)
            throw ErroParaLancar;

        ComandosEnviados.Add(comando);
        
        // Simula resposta automática para comando "K" (teste de conexão)
        if (comando == "K")
        {
            RespostaPendente = "K";
        }
        
        return Task.CompletedTask;
    }

    public Task<string?> ReceberDadosAsync()
    {
        if (ErroParaLancar != null)
            throw ErroParaLancar;

        var resposta = RespostaPendente;
        RespostaPendente = null;
        return Task.FromResult(resposta);
    }

    public void LimparComandosEnviados()
    {
        ComandosEnviados.Clear();
    }
}

