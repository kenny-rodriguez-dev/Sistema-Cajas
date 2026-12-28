using Application.CasosDeUso;
using Domain.Entities;

namespace Pruebas;

// Si alguien usa SQL Server o ASP.NET dentro de las reglas, esta prueba falla.
public class ArquitecturaPruebas
{
    [Theory]
    [InlineData(typeof(GestionCajas))]
    [InlineData(typeof(Caja))]
    public void El_centro_no_depende_de_la_base_de_datos_ni_de_la_web(Type tipo)
    {
        var referencias = tipo.Assembly.GetReferencedAssemblies().Select(r => r.Name!).ToList();

        Assert.DoesNotContain(referencias, r =>
            r is "Infrastructure" or "Backend"
            || r.StartsWith("Microsoft.EntityFrameworkCore")
            || r.StartsWith("Microsoft.AspNetCore"));
    }
}
