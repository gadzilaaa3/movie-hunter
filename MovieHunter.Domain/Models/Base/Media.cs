using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieHunter.Domain.Models.Owned;

namespace MovieHunter.Domain.Models.Base
{
    public abstract class Media
    {
        public required string Title { get; set; }
        public string? AdditionalTitle { get; set; }
        public IEnumerable<Category> Categories { get; set; } = [];
        public required Rating Rating { get; set; }
        public required Poster Poster { get; set; }

        [Url]
        public required string MediaLink { get; set; }
    }
}
