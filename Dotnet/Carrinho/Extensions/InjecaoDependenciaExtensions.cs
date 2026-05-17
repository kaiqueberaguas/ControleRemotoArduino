using Carrinho.Core.Interfaces;
using Carrinho.Core.Servicos;
using Carrinho.ViewModels;

#if WINDOWS || ANDROID
using Carrinho.Servicos;
#endif

namespace Carrinho.Extensions;

public static class InjecaoDependenciaExtensions
{
    public static IServiceCollection AddServicosPlataforma(this IServiceCollection services)
    {
#if WINDOWS
        services.AddSingleton<IServicoBluetooth>(sp => new ServicoBluetooothWindows("COM3"));
#elif ANDROID
        services.AddSingleton<IServicoBluetooth, ServicoBluetoothAndroid>();
#endif
        return services;
    }

    public static IServiceCollection AddServicosAplicacao(this IServiceCollection services)
    {
        services.AddSingleton<IServicoControleCarrinho, ServicoControleCarrinho>();
        return services;
    }

    public static IServiceCollection AddViewModels(this IServiceCollection services)
    {
        services.AddSingleton<ControleViewModel>();
        return services;
    }
}
