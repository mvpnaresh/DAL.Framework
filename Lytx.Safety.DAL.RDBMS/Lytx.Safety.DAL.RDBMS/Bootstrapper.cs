using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace Lytx.Safety.DAL.RDBMS
{
    [ExcludeFromCodeCoverage]
    public static class Bootstrapper
    {
        public static IServiceCollection AddLibraryName(this IServiceCollection services)
        {
            return services;
        }
    }
}