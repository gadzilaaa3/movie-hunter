using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Domain.Models.Owned
{
    public class Rating
    {
        public float? Primary { get; set; }
        public float? Imdb { get; set; }
        public int? RateCount { get; set; }
    }
}
