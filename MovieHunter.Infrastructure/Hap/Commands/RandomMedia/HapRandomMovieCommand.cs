using HtmlAgilityPack;
using MovieHunter.Domain.Models;
using MovieHunter.Domain.Models.Base;
using MovieHunter.Domain.Models.Owned;
using MovieHunter.Infrastructure.Hap.Commands.Common;
using MovieHunter.Infrastructure.Hap.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieHunter.Infrastructure.Hap.Commands.RandomMedia
{
    public class HapRandomMovieCommand(HapMediaConfiguration config) 
        : HapRandomMediaCommand<Movie>(config, config.CinemaUrl)
    {
        protected override Movie GetMediaFromNode(HtmlNode mediaNode)
        {
            string title = GetMediaTitleFromNode(mediaNode);
            string? additionalTitle = GetMediaAdditionalTitleFromNode(mediaNode);
            Poster poster = GetMediaPosterFromNode(mediaNode);
            IEnumerable<Category> categories = GetMediaCategoriesFromNode(mediaNode);
            Rating rating = GetMediaRatingFromNode(mediaNode);
            string mediaLink = GetMediaLinkFromNode(mediaNode);

            Movie movie = new()
            {
                Title = title,
                AdditionalTitle = additionalTitle,
                Poster = poster,
                Categories = categories,
                Rating = rating,
                MediaLink = mediaLink
            };

            return movie;
        }
    }
}
