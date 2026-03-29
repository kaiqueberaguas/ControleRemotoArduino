using Carrinho.Core.Interfaces;
using System.IO.Ports;

namespace Carrinho.Servicos;

public class ServicoBluetooothWindows : IServicoBluetooth, IAsyncDisposable
{
    private SerialPort? _portaSerial;
    private readonly string _nomePorta;
    private bool _disposed;
    private const int BAUD_RATE = 9600;
    private const int TIMEOUT_MS = 1000;

    public bool IsConectado => _portaSerial?.IsOpen ?? false;

    public ServicoBluetooothWindows(string nomePorta = "COM3")
    {
        _nomePorta = nomePorta ?? throw new ArgumentNullException(nameof(nomePorta));
    }

    public async Task ConectarAsync(string nomeDispositivo)
    {
        ThrowIfDisposed();

        try
        {
            if (IsConectado)
            {
                await DesconectarAsync();
            }

            _portaSerial = new SerialPort(_nomePorta, BAUD_RATE, Parity.None, 8, StopBits.One)
            {
                ReadTimeout = TIMEOUT_MS,
                WriteTimeout = TIMEOUT_MS
            };

            await Task.Run(() => _portaSerial.Open());
            
            await Task.Delay(100);
        }
        catch (Exception ex)
        {
            _portaSerial?.Dispose();
            _portaSerial = null;
            throw new InvalidOperationException($"Falha ao conectar na porta {_nomePorta}: {ex.Message}", ex);
        }
    }

    public async Task DesconectarAsync()
    {
        try
        {
            if (_portaSerial?.IsOpen == true)
            {
                await Task.Run(() =>
                {
                    _portaSerial.Close();
                    _portaSerial.Dispose();
                });
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Falha ao desconectar: {ex.Message}", ex);
        }
        finally
        {
            _portaSerial = null;
        }
    }

    public async Task EnviarComandoAsync(string comando)
    {
        ThrowIfDisposed();

        if (string.IsNullOrEmpty(comando))
        {
            throw new ArgumentException("Comando não pode ser vazio", nameof(comando));
        }

        if (!IsConectado)
        {
            throw new InvalidOperationException("Porta serial não está conectada");
        }

        try
        {
            await Task.Run(() => _portaSerial!.Write(comando));
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Falha ao enviar comando '{comando}': {ex.Message}", ex);
        }
    }

    public async Task<string?> ReceberDadosAsync()
    {
        ThrowIfDisposed();

        if (!IsConectado)
        {
            throw new InvalidOperationException("Porta serial não está conectada");
        }

        try
        {
            return await Task.Run(() =>
            {
                try
                {
                    return _portaSerial!.ReadLine();
                }
                catch (TimeoutException)
                {
                    return null;
                }
            });
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Falha ao receber dados: {ex.Message}", ex);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        await DesconectarAsync();
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(GetType().Name, "O objeto foi descartado");
        }
    }
}
