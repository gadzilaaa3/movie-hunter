using MovieHunter.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Application.Common.Interfaces.Base
{
    public interface IMediaParser<T>
        where T : Media
    {
        public T GetRandomMedia();
    }
}
