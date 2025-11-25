using MovieHunter.Application.Common.Interfaces.Base;
using MovieHunter.Application.Common.Interfaces.Commands;
using MovieHunter.Domain.Models;
using MovieHunter.Infrastructure.Hap.Commands.RandomMedia;
using MovieHunter.Infrastructure.Hap.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Infrastructure.Hap.Commands.Factories
{
    public class HapMovieCommandFactory
        (HapMediaConfiguration configuration) : HapMediaCommandFactory<Movie>(configuration)
    {
        public override IMediaCommand<Movie?> CreateRandomMediaCommand()
        {
            return new HapRandomMovieCommand(Configuration);
        }
    }
}
