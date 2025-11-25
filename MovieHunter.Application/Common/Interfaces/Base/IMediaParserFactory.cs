using MovieHunter.Application.Common.Interfaces.Parsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Application.Common.Interfaces.Base
{
    public interface IMediaParserFactory
    {
        public IMovieParser CreateMovieParser();
        public ISerialParser CreateSerialParser();
        public ITvshowParser CreateTvshowParser();
    }
}
