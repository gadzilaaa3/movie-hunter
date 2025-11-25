using MovieHunter.Application.Common.Interfaces.Base;
using MovieHunter.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Application.Common.Interfaces.Commands
{
    public interface IMultipleMediaCommand<T> : IBaseCommand<IEnumerable<T>>
        where T : Media
    {

    }
}
