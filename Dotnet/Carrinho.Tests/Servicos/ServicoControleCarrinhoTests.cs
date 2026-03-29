using Carrinho.Core.Servicos;
using Carrinho.Tests.Mocks;
using Xunit;

namespace Carrinho.Tests.Servicos;

public class ServicoControleCarrinhoTests
{
    [Fact]
    public async Task MoverFrenteAsync_DeveEnviarComandoW()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock();
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act
        await servico.MoverFrenteAsync();

        // Assert
        Assert.Single(mockBluetooth.ComandosEnviados);
        Assert.Equal("W", mockBluetooth.ComandosEnviados[0]);
    }

    [Fact]
    public async Task MoverEsquerdaAsync_DeveEnviarComandoA()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock();
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act
        await servico.MoverEsquerdaAsync();

        // Assert
        Assert.Single(mockBluetooth.ComandosEnviados);
        Assert.Equal("A", mockBluetooth.ComandosEnviados[0]);
    }

    [Fact]
    public async Task MoverReAsync_DeveEnviarComandoS()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock();
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act
        await servico.MoverReAsync();

        // Assert
        Assert.Single(mockBluetooth.ComandosEnviados);
        Assert.Equal("S", mockBluetooth.ComandosEnviados[0]);
    }

    [Fact]
    public async Task MoverDireitaAsync_DeveEnviarComandoD()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock();
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act
        await servico.MoverDireitaAsync();

        // Assert
        Assert.Single(mockBluetooth.ComandosEnviados);
        Assert.Equal("D", mockBluetooth.ComandosEnviados[0]);
    }

    [Fact]
    public async Task PararAsync_DeveEnviarComandoX()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock();
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act
        await servico.PararAsync();

        // Assert
        Assert.Single(mockBluetooth.ComandosEnviados);
        Assert.Equal("X", mockBluetooth.ComandosEnviados[0]);
    }

    [Fact]
    public async Task TestarConexaoAsync_QuandoConectado_DeveRetornarTrue()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock { IsConectado = true };
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act
        var resultado = await servico.TestarConexaoAsync();

        // Assert
        Assert.True(resultado);
        Assert.Single(mockBluetooth.ComandosEnviados);
        Assert.Equal("K", mockBluetooth.ComandosEnviados[0]);
    }

    [Fact]
    public async Task TestarConexaoAsync_QuandoDesconectado_DeveRetornarFalse()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock { IsConectado = false };
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act
        var resultado = await servico.TestarConexaoAsync();

        // Assert
        Assert.False(resultado);
        Assert.Empty(mockBluetooth.ComandosEnviados);
    }

    [Fact]
    public async Task TestarConexaoAsync_QuandoErro_DeveRetornarFalse()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock
        {
            IsConectado = true,
            ErroParaLancar = new Exception("Erro ao enviar")
        };
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act
        var resultado = await servico.TestarConexaoAsync();

        // Assert
        Assert.False(resultado);
    }

    [Fact]
    public async Task MoverFrenteAsync_QuandoDesconectado_DeveLanguarExcecao()
    {
        // Arrange
        var mockBluetooth = new ServicoBluetooothMock { IsConectado = false };
        var servico = new ServicoControleCarrinho(mockBluetooth);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => servico.MoverFrenteAsync());
    }

    [Fact]
    public void Construtor_ComBluetooothNulo_DeveLanguarException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new ServicoControleCarrinho(null!));
    }
}
