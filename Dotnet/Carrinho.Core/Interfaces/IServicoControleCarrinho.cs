namespace Carrinho.Core.Interfaces;

public interface IServicoControleCarrinho
{
    Task ConectarAsync(string nomeDispositivo);
    Task MoverFrenteAsync();
    Task MoverEsquerdaAsync();
    Task MoverReAsync();
    Task MoverDireitaAsync();
    Task PararAsync();
    Task<bool> TestarConexaoAsync();
}
