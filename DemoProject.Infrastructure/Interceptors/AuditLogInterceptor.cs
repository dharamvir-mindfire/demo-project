using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DemoProject.Infrastructure.Interceptors
{
    public class AuditLogInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>>
            SavingChangesAsync(

                DbContextEventData eventData,

                InterceptionResult<int> result,

                CancellationToken cancellationToken = default)

        {

            var context = eventData.Context;

            if (context != null)

            {

                var changes = context.ChangeTracker

                    .Entries()

                    .Where(e => e.State == EntityState.Added ||

                                e.State == EntityState.Modified ||

                                e.State == EntityState.Deleted);

                foreach (var entry in changes)

                {

                    Console.WriteLine(

                        $"Entity: {entry.Entity.GetType().Name}, " +

                        $"Operation: {entry.State}");

                }

            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);

        }
        public override InterceptionResult<int>
            SavingChanges(

                DbContextEventData eventData,

                InterceptionResult<int> result)

        {

            var context = eventData.Context;

            if (context != null)

            {

                var changes = context.ChangeTracker

                    .Entries()

                    .Where(e => e.State == EntityState.Added ||

                                e.State == EntityState.Modified ||

                                e.State == EntityState.Deleted);

                foreach (var entry in changes)

                {

                    Console.WriteLine(

                        $"Entity: {entry.Entity.GetType().Name}, " +

                        $"Operation: {entry.State}");

                }

            }

            return base.SavingChanges(eventData, result);

        }

    }
}
