using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace MultiLangTest.Controllers
{
    public class SitemapController : Controller
    {
        [Route("sitemap.xml")]
        public IActionResult Index()
        {
            var pages = new[]
            {
            "/home/index"
        };

            var cultures = new[] { "tr", "en", "es" };

            var sb = new StringBuilder();

            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" xmlns:xhtml=\"http://www.w3.org/1999/xhtml\">");

            foreach (var page in pages)
            {
                sb.AppendLine("<url>");
                sb.AppendLine($"<loc>https://site.com/tr{page}</loc>");

                foreach (var culture in cultures)
                {
                    sb.AppendLine($"<xhtml:link rel=\"alternate\" hreflang=\"{culture}\" href=\"https://site.com/{culture}{page}\" />");
                }

                sb.AppendLine("</url>");
            }

            sb.AppendLine("</urlset>");

            return Content(sb.ToString(), "text/xml");
        }
    }
}
