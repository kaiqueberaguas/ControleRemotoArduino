namespace Carrinho.Core.Interfaces;

public interface IServicoBluetooth
{
    Task ConectarAsync(string nomeDispositivo);
    Task DesconectarAsync();
    Task EnviarComandoAsync(string comando);
    Task<string?> ReceberDadosAsync();
    bool IsConectado { get; }
}
