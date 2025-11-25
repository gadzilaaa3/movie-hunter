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
    public class HapSerialCommandFactory(HapMediaConfiguration configuration) 
        : HapMediaCommandFactory<Serial>(configuration)
    {
        public override IMediaCommand<Serial?> CreateRandomMediaCommand()
        {
            return new HapRandomSerialCommand(Configuration);
        }
    }
}
