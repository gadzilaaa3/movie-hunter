using MovieHunter.Application.Common.Interfaces.Base;
using MovieHunter.Application.Common.Interfaces.Parsers;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Application.Common
{
    public sealed class MediaContext : IMediaContext
    {
        private bool m_IsDisposed;
        
        private IMediaParserFactory m_Factory;

        private Lazy<IMovieParser> m_MovieParser = null!;
        private Lazy<ISerialParser> m_SerialParser = null!;
        private Lazy<ITvshowParser> m_TvshowParser = null!;

        public IMovieParser MovieParser => m_MovieParser.Value;
        public ISerialParser SerialParser => m_SerialParser.Value;
        public ITvshowParser TvshowParser => m_TvshowParser.Value;

        public MediaContext(IMediaParserFactory factory)
        {
            m_Factory = factory;
            ParsersInitializing();
        }

        private void ParsersInitializing()
        {
            m_MovieParser = new(() => m_Factory.CreateMovieParser(), 
                isThreadSafe: true);
            m_SerialParser = new(() => m_Factory.CreateSerialParser(),
                isThreadSafe: true);
            m_TvshowParser = new(() => m_Factory.CreateTvshowParser(), 
                isThreadSafe: true);
        }

        public void SetFactory(IMediaParserFactory factory)
        {
            m_Factory = factory;
            ParsersInitializing();
        }

        private void Dispose(bool disposing)
        {
            if (!m_IsDisposed)
            {
                if (disposing)
                {
                    // Освобождаем управляемые ресурсы
                    
                }
                // Освобождаем неуправляемые объекты
                m_MovieParser = null;
                m_SerialParser = null;
                m_TvshowParser = null;

                m_IsDisposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        ~MediaContext()
        {
            Dispose(false);
        }
    }
}
