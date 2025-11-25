using MovieHunter.Application.Common.Interfaces.Parsers;
using MovieHunter.Domain.Models;
using MovieHunter.Infrastructure.Hap.Commands.Factories;
using MovieHunter.Infrastructure.Hap.Parsers.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Infrastructure.Hap.Parsers
{
    public class HapSerialParser(HapSerialCommandFactory factory)
        : BaseHapMediaParser<Serial>(factory), ISerialParser
    {
    }
}
