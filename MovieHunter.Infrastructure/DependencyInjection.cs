using Microsoft.Extensions.Configuration;
using MovieHunter.Application.Common;
using MovieHunter.Application.Common.Interfaces.Base;
using MovieHunter.Application.Common.Interfaces.Parsers;
using MovieHunter.Infrastructure.Hap.Commands.Factories;
using MovieHunter.Infrastructure.Hap.Common;
using MovieHunter.Infrastructure.Hap.Parsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
           this IServiceCollection services, IConfiguration configuration)
        {
            var section = configuration
                .GetSection(nameof(HapMediaConfiguration));

            HapMediaConfiguration infrastructureConfig =
                section.Get<HapMediaConfiguration>();

            services.AddSingleton<IMediaContext, MediaContext>(provider =>
            {
                var factory = new HapMediaParserFactory(infrastructureConfig);
                var context = new MediaContext(factory);

                return context;
            });
            
            return services;
        }
    }
}
