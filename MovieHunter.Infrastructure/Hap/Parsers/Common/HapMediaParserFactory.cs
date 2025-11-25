using MovieHunter.Application.Common.Interfaces.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MovieHunter.Infrastructure.Hap.Parsers;
using MovieHunter.Application.Common.Interfaces.Parsers;
using MovieHunter.Infrastructure.Hap.Commands.Factories;

namespace MovieHunter.Infrastructure.Hap.Common
{
    public class HapMediaParserFactory : IMediaParserFactory
    {
        private readonly HapMediaConfiguration m_Configuration;

        public HapMediaParserFactory(IOptions<HapMediaConfiguration> configuration)
        {
            m_Configuration = configuration.Value;
        }

        public HapMediaParserFactory(HapMediaConfiguration configuration)
        {
            m_Configuration = configuration;
        }

        public IMovieParser CreateMovieParser()
        {
            var commandsFactory = new HapMovieCommandFactory(m_Configuration);
            return new HapMovieParser(commandsFactory);
        }

        public ISerialParser CreateSerialParser()
        {
            var commandsFactory = new HapSerialCommandFactory(m_Configuration);
            return new HapSerialParser(commandsFactory);
        }

        public ITvshowParser CreateTvshowParser()
        {
            var commandsFactory = new HapTvshowCommandFactory(m_Configuration);
            return new HapTvshowParser(commandsFactory);
        }
    }
}
