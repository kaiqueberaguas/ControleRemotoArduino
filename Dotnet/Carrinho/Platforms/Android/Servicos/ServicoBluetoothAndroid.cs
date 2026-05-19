using Android.Bluetooth;
using Carrinho.Core.Interfaces;
using Java.Util;
using System.Text;

namespace Carrinho.Servicos;

public class ServicoBluetoothAndroid : IServicoBluetooth, IAsyncDisposable
{
    private BluetoothSocket? _socket;
    private Stream? _outputStream;
    private Stream? _inputStream;
    private bool _disposed;

    private static readonly UUID SppUuid = UUID.FromString("00001101-0000-1000-8000-00805F9B34FB")!;

    public bool IsConectado => _socket?.IsConnected ?? false;

    public async Task ConectarAsync(string nomeDispositivo)
    {
        ThrowIfDisposed();

        if (IsConectado)
            await DesconectarAsync();

        var adapter = BluetoothAdapter.DefaultAdapter
            ?? throw new InvalidOperationException("Bluetooth não disponível neste dispositivo.");

        var device = adapter.BondedDevices?
            .FirstOrDefault(d => d.Name == nomeDispositivo || d.Address == nomeDispositivo)
            ?? throw new InvalidOperationException($"Dispositivo '{nomeDispositivo}' não encontrado entre os pareados.");

        _socket = device.CreateRfcommSocketToServiceRecord(SppUuid)
            ?? throw new InvalidOperationException("Não foi possível criar socket Bluetooth.");

        try
        {
            await Task.Run(() => _socket.Connect());
            _outputStream = _socket.OutputStream;
            _inputStream = _socket.InputStream;
        }
        catch (Exception ex)
        {
            _socket.Dispose();
            _socket = null;
            throw new InvalidOperationException($"Falha ao conectar em '{nomeDispositivo}': {ex.Message}", ex);
        }
    }

    public async Task DesconectarAsync()
    {
        try
        {
            if (_socket is not null)
            {
                await Task.Run(() =>
                {
                    _inputStream?.Dispose();
                    _outputStream?.Dispose();
                    _socket.Close();
                    _socket.Dispose();
                });
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Falha ao desconectar: {ex.Message}", ex);
        }
        finally
        {
            _inputStream = null;
            _outputStream = null;
            _socket = null;
        }
    }

    public async Task EnviarComandoAsync(string comando)
    {
        ThrowIfDisposed();

        if (string.IsNullOrEmpty(comando))
            throw new ArgumentException("Comando não pode ser vazio", nameof(comando));

        if (!IsConectado || _outputStream is null)
            throw new InvalidOperationException("Bluetooth não está conectado.");

        try
        {
            var bytes = Encoding.ASCII.GetBytes(comando);
            await _outputStream.WriteAsync(bytes);
            await _outputStream.FlushAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Falha ao enviar comando '{comando}': {ex.Message}", ex);
        }
    }

    public async Task<string?> ReceberDadosAsync()
    {
        ThrowIfDisposed();

        if (!IsConectado || _inputStream is null)
            throw new InvalidOperationException("Bluetooth não está conectado.");

        try
        {
            var buffer = new byte[256];
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));

            int bytesLidos = await _inputStream.ReadAsync(buffer, cts.Token);
            return bytesLidos > 0 ? Encoding.ASCII.GetString(buffer, 0, bytesLidos) : null;
        }
        catch (OperationCanceledException)
        {
            return null;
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
            throw new ObjectDisposedException(GetType().Name, "O objeto foi descartado.");
    }
}
