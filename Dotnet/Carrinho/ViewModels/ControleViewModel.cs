using Carrinho.Core.Interfaces;
using System.Collections.ObjectModel;

namespace Carrinho.ViewModels;

public class ControleViewModel
{
    private readonly IServicoControleCarrinho _servicoControle;
    private readonly Dictionary<string, bool> _teclasPrecionadas;
    private CancellationTokenSource? _cancellationToken;

    public ObservableCollection<string> LogMovimentos { get; } = new();

    public ControleViewModel(IServicoControleCarrinho servicoControle)
    {
        _servicoControle = servicoControle ?? throw new ArgumentNullException(nameof(servicoControle));
        _teclasPrecionadas = new Dictionary<string, bool>
        {
            { "W", false },
            { "A", false },
            { "S", false },
            { "D", false },
            { "X", false },
            { "K", false }
        };
    }

    public async Task ConectarAsync(string nomeDispositivo)
    {
        try
        {
            AdicionarLogMovimento($"Conectando em '{nomeDispositivo}'...");
            await _servicoControle.ConectarAsync(nomeDispositivo);
            AdicionarLogMovimento($"Conectado em '{nomeDispositivo}' ✓");
        }
        catch (Exception ex)
        {
            AdicionarLogMovimento($"Erro ao conectar: {ex.Message}");
        }
    }

    public async void OnKeyDown(string tecla)
    {
        if (!_teclasPrecionadas.ContainsKey(tecla.ToUpper()))
            return;

        // Se a tecla já está pressionada, não faz nada
        if (_teclasPrecionadas[tecla.ToUpper()])
            return;

        _teclasPrecionadas[tecla.ToUpper()] = true;

        try
        {
            switch (tecla.ToUpper())
            {
                case "W":
                    await _servicoControle.MoverFrenteAsync();
                    AdicionarLogMovimento("Frente pressionado");
                    break;
                case "A":
                    await _servicoControle.MoverEsquerdaAsync();
                    AdicionarLogMovimento("Esquerda pressionado");
                    break;
                case "S":
                    await _servicoControle.MoverReAsync();
                    AdicionarLogMovimento("Ré pressionado");
                    break;
                case "D":
                    await _servicoControle.MoverDireitaAsync();
                    AdicionarLogMovimento("Direita pressionado");
                    break;
                case "X":
                    await _servicoControle.PararAsync();
                    AdicionarLogMovimento("Parar");
                    break;
                case "K":
                    await TestarConexaoAsync();
                    break;
            }
        }
        catch (InvalidOperationException ex)
        {
            AdicionarLogMovimento($"Erro: {ex.Message}");
        }
    }

    public async void OnKeyUp(string tecla)
    {
        if (!_teclasPrecionadas.ContainsKey(tecla.ToUpper()))
            return;

        // Se a tecla não está pressionada, não faz nada
        if (!_teclasPrecionadas[tecla.ToUpper()])
            return;

        _teclasPrecionadas[tecla.ToUpper()] = false;

        try
        {
            // Quando soltar qualquer tecla de movimento, para o carrinho
            if (tecla.ToUpper() != "X" && tecla.ToUpper() != "K")
            {
                await _servicoControle.PararAsync();
                AdicionarLogMovimento($"{tecla.ToUpper()} solto - Parando");
            }
        }
        catch (InvalidOperationException ex)
        {
            AdicionarLogMovimento($"Erro ao soltar: {ex.Message}");
        }
    }

    public async Task TestarConexaoAsync()
    {
        try
        {
            var conectado = await _servicoControle.TestarConexaoAsync();
            if (conectado)
            {
                AdicionarLogMovimento("Teste de Conexão: OK ✓");
            }
            else
            {
                AdicionarLogMovimento("Teste de Conexão: FALHOU ✗");
            }
        }
        catch (Exception ex)
        {
            AdicionarLogMovimento($"Erro ao testar conexão: {ex.Message}");
        }
    }

    private void AdicionarLogMovimento(string mensagem)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            LogMovimentos.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {mensagem}");
            
            // Mantém apenas os últimos 50 logs
            while (LogMovimentos.Count > 50)
            {
                LogMovimentos.RemoveAt(LogMovimentos.Count - 1);
            }
        });
    }

    public void Limpar()
    {
        LogMovimentos.Clear();
        foreach (var tecla in _teclasPrecionadas.Keys.ToList())
        {
            _teclasPrecionadas[tecla] = false;
        }
    }
}
