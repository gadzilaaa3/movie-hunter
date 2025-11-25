using MovieHunter.Application.Common.Interfaces.Commands;
using MovieHunter.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Application.Common.Interfaces.Base
{
    public interface IMediaCommandFactory<T>
        where T : Media
    {
        public IMediaCommand<T?> CreateRandomMediaCommand();
    }
}
