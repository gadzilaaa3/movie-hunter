using MovieHunter.Application.Common.Interfaces.Parsers;
using MovieHunter.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Application.Common.Interfaces.Base
{
    public interface IMediaContext : IDisposable
    {
        public void SetFactory(IMediaParserFactory factory);
        public IMovieParser MovieParser { get; }
        public ISerialParser SerialParser { get; }
        public ITvshowParser TvshowParser { get; }
    }
}
