using HtmlAgilityPack;
using MovieHunter.Application.Common.Interfaces.Base;
using MovieHunter.Domain.Models.Base;
using MovieHunter.Domain.Models.Owned;
using MovieHunter.Infrastructure.Hap.Commands.Factories;
using MovieHunter.Infrastructure.Hap.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MovieHunter.Infrastructure.Hap.Parsers.Common
{
    public abstract class BaseHapMediaParser<T>
        (HapMediaCommandFactory<T> factory) : IMediaParser<T>
        where T : Media
    {
        protected HapMediaCommandFactory<T> Factory { get; set; } = factory;

        public T GetRandomMedia()
        {
            var command = Factory.CreateRandomMediaCommand();
            command.Execute();

            return command.Result;
        }
    }
}
