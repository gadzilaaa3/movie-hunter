using HtmlAgilityPack;
using MovieHunter.Application.Common.Interfaces.Commands;
using MovieHunter.Domain.Models;
using MovieHunter.Domain.Models.Base;
using MovieHunter.Domain.Models.Owned;
using MovieHunter.Infrastructure.Hap.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MovieHunter.Infrastructure.Hap.Commands.Common
{
    public abstract class HapRandomMediaCommand<T>
        (HapMediaConfiguration config, string resourceUrl) : IMediaCommand<T?>
        where T : Media
    {
        private bool m_IsDisposed;

        protected HapMediaConfiguration Configuration { get; set; } = config;
        protected string ResourceUrl { get; set; } = resourceUrl;

        public bool IsSuccess { get; protected set; } = false;
        public Exception? Error { get; protected set; }
        public T? Result { get; protected set; }

        protected abstract T GetMediaFromNode(HtmlNode mediaNode);

        public virtual void Execute()
        {
            var web = new HtmlWeb();
            var random = new Random();
            var mediaDoc = web.Load(ResourceUrl).DocumentNode;

            int pageCount = GetMediaPageCount(mediaDoc);
            int randomPage = random.Next(1, pageCount + 1);

            var uri = new Uri(new Uri(ResourceUrl), $"?page={randomPage}");
            var doc = web.Load(uri);

            var mediaNodes = GetMediaNodes(doc.DocumentNode);

            var randomIndex = random.Next(0, mediaNodes.Count);
            var randomMovieNode = mediaNodes.ElementAt(randomIndex);

            Result = GetMediaFromNode(randomMovieNode);
            IsSuccess = true;
        }

        protected virtual int GetMediaPageCount(HtmlNode htmlNode)
        {
            int pageCount = 1;

            var listPagerNode = htmlNode
                .SelectSingleNode("//div[@data-logger='ListPager']");

            if (listPagerNode is null)
                return pageCount;

            var lastPageNode = listPagerNode
                .SelectSingleNode(".//a[last()][@class='p-pager__list__item']");

            pageCount = int.Parse(lastPageNode.InnerText);

            return pageCount;
        }

        protected virtual HtmlNodeCollection GetMediaNodes(HtmlNode htmlNode)
        {
            var mediaNodes = htmlNode
                .SelectNodes("//*[@data-logger=\"ListItem\"]");

            return mediaNodes;
        }

        protected virtual string GetMediaTitleFromNode(HtmlNode mediaNode)
        {
            string title = mediaNode.SelectSingleNode("./div[2]/span[1]").InnerText;

            return title;
        }

        protected virtual string? GetMediaAdditionalTitleFromNode(HtmlNode mediaNode)
        {
            string? additionalTitle;

            bool hasAdditionalTitle = mediaNode
                .SelectSingleNode("./div[2]").ChildNodes.Count > 2;

            if (hasAdditionalTitle)
            {
                additionalTitle = mediaNode
                    .SelectSingleNode("./div[2]/span[2]").InnerText;
            }
            else
            {
                additionalTitle = null;
            }

            return additionalTitle;
        }

        protected virtual Poster GetMediaPosterFromNode(HtmlNode mediaNode)
        {
            string posterUrl = mediaNode.SelectSingleNode("./div[1]//img[1]")
                .GetAttributeValue("src", "");

            Poster poster = new()
            {
                Url = posterUrl,
            };

            return poster;
        }

        protected virtual IEnumerable<Category> GetMediaCategoriesFromNode(HtmlNode mediaNode)
        {
            List<Category> categories = [];

            HtmlNodeCollection categoryNodes;
            categoryNodes = mediaNode.SelectNodes("./div[2]/div/a");

            foreach (var categoryNode in categoryNodes)
            {
                categories.Add(new Category() { Title = categoryNode.InnerText });
            }

            return categories;
        }

        protected virtual Rating GetMediaRatingFromNode(HtmlNode mediaNode)
        {
            var ratingsNode = mediaNode
                .SelectSingleNode("./div[last()]/div[1]/div[1]/div[1]");

            var imdbNode = ratingsNode
                .SelectSingleNode(".//div[contains(@class, \"p-rate-flag__imdb-inner\")]");

            float? imdb = null;
            if (imdbNode != null)
            {
                imdb = float.Parse(imdbNode
                .SelectSingleNode(".//span[contains(@class, \"p-rate-flag__imdb-text\")]")
                .InnerText);
            }

            var ratingNode = ratingsNode
                .SelectSingleNode(".//div[contains(@class, \"p-rate-flag__inner\")]");

            float? primaryRate = null;
            if (ratingNode != null)
            {
                primaryRate = float.Parse(ratingNode
                .SelectSingleNode(".//span[contains(@class, \"p-rate-flag__text\")]")
                .InnerText);
            }

            var raterViewNode = mediaNode
                .SelectSingleNode("./div[last()]/div[1]/div[2]");
            var rateCountNode = raterViewNode
                .SelectSingleNode(".//div[contains(@class, \"p-rates__rater-count\")]");

            int? rateCount = null;
            if (rateCountNode != null)
            {
                var clearedString = Regex.Match(rateCountNode.InnerText,
                    @"\d+", RegexOptions.ECMAScript).Value;
                rateCount = int.Parse(clearedString);
            }

            Rating rating = new()
            {
                Imdb = imdb,
                Primary = primaryRate,
                RateCount = rateCount,
            };

            return rating;
        }

        protected virtual string GetMediaLinkFromNode(HtmlNode mediaNode)
        {
            string url = mediaNode.SelectSingleNode("./div[2]/span[1]/a[@href]")
                .GetAttributeValue("href", "");

            return new Uri(new Uri(ResourceUrl), url).ToString();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!m_IsDisposed)
            {
                if (disposing)
                {

                }
                m_IsDisposed = true;
            }
        }

        ~HapRandomMediaCommand()
        {
            Dispose(disposing: false);
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
