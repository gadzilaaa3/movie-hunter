using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Domain.Models.Owned
{
    public class Poster
    {
        [Url]
        public required string Url { get; set; }
    }
}
