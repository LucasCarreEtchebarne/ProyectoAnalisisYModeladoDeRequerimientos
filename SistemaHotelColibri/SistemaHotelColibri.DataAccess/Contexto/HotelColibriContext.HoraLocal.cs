using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;

namespace SistemaHotelColibri.DataAccess.Contexto;

public partial class HotelColibriContext
{
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AsignarHoraCostaRica();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        AsignarHoraCostaRica();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void AsignarHoraCostaRica()
    {
        foreach (var entrada in ChangeTracker.Entries().Where(e => e.State == EntityState.Added))
        {
            foreach (var propiedad in entrada.Properties)
            {
                var sql = propiedad.Metadata.GetDefaultValueSql();
                if (sql == null || !sql.Contains("sysdatetime", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                switch (propiedad.CurrentValue)
                {
                    case DateTime fecha when fecha == default:
                        propiedad.CurrentValue = HoraCostaRica.Ahora;
                        break;
                    case DateOnly dia when dia == default:
                        propiedad.CurrentValue = HoraCostaRica.Hoy;
                        break;
                }
            }
        }
    }
}
