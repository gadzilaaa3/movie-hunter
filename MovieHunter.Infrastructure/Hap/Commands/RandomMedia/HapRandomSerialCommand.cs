using HtmlAgilityPack;
using MovieHunter.Domain.Models;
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
    public class HapRandomSerialCommand(HapMediaConfiguration config) 
        : HapRandomMediaCommand<Serial>(config, config.SeriesUrl)
    {
        protected override Serial GetMediaFromNode(HtmlNode mediaNode)
        {
            string title = GetMediaTitleFromNode(mediaNode);
            string? additionalTitle = GetMediaAdditionalTitleFromNode(mediaNode);
            Poster poster = GetMediaPosterFromNode(mediaNode);
            IEnumerable<Category> categories = GetMediaCategoriesFromNode(mediaNode);
            Rating rating = GetMediaRatingFromNode(mediaNode);
            string mediaLink = GetMediaLinkFromNode(mediaNode);

            Serial serial = new()
            {
                Title = title,
                AdditionalTitle = additionalTitle,
                Poster = poster,
                Categories = categories,
                Rating = rating,
                MediaLink = mediaLink
            };

            return serial;
        }
    }
}
