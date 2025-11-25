using Microsoft.Extensions.Configuration;
using MovieHunter.Infrastructure.Hap.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Tests.IntegrationTests.Helpers
{
    public static class ConfigurationHelper
    {
        public static HapMediaConfiguration GetHapMediaConfiguration()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json").Build();

            var section = config.GetSection(nameof(HapMediaConfiguration));
            var hapMediaConfiguration = section.Get<HapMediaConfiguration>();

            return hapMediaConfiguration;
        }
    }
}
