using Carrinho.Core.Interfaces;

namespace Carrinho.Servicos;

public static class BluetoothServiceExtensions
{
    public static IServiceCollection AddBluetoothServices(this IServiceCollection services, string portaCom = "COM3")
    {
        services.AddSingleton<IServicoBluetooth>(sp => new ServicoBluetooothWindows(portaCom));
        return services;
    }
}
