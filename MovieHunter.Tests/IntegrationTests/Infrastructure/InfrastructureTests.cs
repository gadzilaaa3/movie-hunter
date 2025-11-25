using MovieHunter.Application.Common;
using MovieHunter.Application.Common.Interfaces.Base;
using MovieHunter.Domain.Models.Base;
using MovieHunter.Infrastructure.Hap.Common;
using MovieHunter.Tests.IntegrationTests.Helpers;

namespace MovieHunter.Tests.IntegrationTests.Infrastructure
{
    [TestClass]
    public class InfrastructureTests
    {
        [TestMethod]
        public void MainTest()
        {
            var config = ConfigurationHelper.GetHapMediaConfiguration();
            var parsersFactory = new HapMediaParserFactory(config);

            var context = new MediaContext(parsersFactory);

            IEnumerable<Media> mediaList =
            [
                context.MovieParser.GetRandomMedia(),
                context.TvshowParser.GetRandomMedia(),
                context.SerialParser.GetRandomMedia(),
            ];

            Assert.AreEqual(mediaList.Count(), 3);
        }
    }
}
