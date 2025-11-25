using MovieHunter.Domain.Models;
using MovieHunter.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Application.Common.Interfaces.Base
{
    public interface IBaseCommand<TResult> : IDisposable
    {
        public bool IsSuccess { get; }
        public Exception? Error { get; }
        public TResult Result { get; }
        public void Execute();
    }
}
