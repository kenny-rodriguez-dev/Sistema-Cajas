using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data;

// Aplica las migraciones y crea los datos de prueba mientras la API ya está encendida.
// La base gratuita de Azure se duerme y puede tardar en despertar, por eso lo intento varias veces.
public class PreparacionDeLaBase : BackgroundService
{
    private static readonly TimeSpan Espera = TimeSpan.FromSeconds(10);

    private readonly IServiceScopeFactory _alcances;
    private readonly IConfiguration _configuracion;
    private readonly ILogger<PreparacionDeLaBase> _registro;
    private readonly TaskCompletionSource _lista = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public PreparacionDeLaBase(
        IServiceScopeFactory alcances, IConfiguration configuracion, ILogger<PreparacionDeLaBase> registro)
    {
        _alcances = alcances;
        _configuracion = configuracion;
        _registro = registro;
    }

    // Termina cuando la base ya se puede usar.
    public Task Lista => _lista.Task;

    protected override async Task ExecuteAsync(CancellationToken cancelar)
    {
        for (var intento = 1; !cancelar.IsCancellationRequested; intento++)
        {
            try
            {
                using var alcance = _alcances.CreateScope();
                var contexto = alcance.ServiceProvider.GetRequiredService<AppDbContext>();
                await contexto.Database.MigrateAsync(cancelar);
                await SembradorDeDatos.SembrarAsync(contexto, _configuracion.GetValue<bool>("Demo"));

                _lista.SetResult();
                return;
            }
            catch (Exception error) when (!cancelar.IsCancellationRequested)
            {
                _registro.LogWarning("La base de datos no está lista (intento {Intento}): {Error}", intento, error.Message);
                await Task.Delay(Espera, cancelar);
            }
        }
    }
}
