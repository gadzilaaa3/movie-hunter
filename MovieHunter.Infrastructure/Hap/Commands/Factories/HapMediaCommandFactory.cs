using MovieHunter.Application.Common.Interfaces.Base;
using MovieHunter.Application.Common.Interfaces.Commands;
using MovieHunter.Domain.Models.Base;
using MovieHunter.Infrastructure.Hap.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Infrastructure.Hap.Commands.Factories
{
    public abstract class HapMediaCommandFactory<T>
        (HapMediaConfiguration configuration) : IMediaCommandFactory<T>
        where T : Media
    {
        protected HapMediaConfiguration Configuration { get; set; } = configuration;

        public abstract IMediaCommand<T?> CreateRandomMediaCommand();
    }
}
