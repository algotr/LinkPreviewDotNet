using HtmlAgilityPack;

namespace LinkPreview.Services
{
    public class LinkPreviewService : ILinkPreviewService
    {
        private readonly IHttpClientFactory _clientFactory;

        public LinkPreviewService(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }
        public async Task<LinkPreviewDto?> GetPreviewAsync(string url)
        {
            if(string.IsNullOrWhiteSpace(url) || !Uri.IsWellFormedUriString(url, UriKind.Absolute))
            {
                return null;
            }

            try
            {
                var client = _clientFactory.CreateClient("LinkPreviewClient");
                // Fetch HTML content from the target site
                var html = await client.GetStringAsync(url);

                var doc = new HtmlDocument();
                doc.LoadHtml(html);
                
                // Helper function to query various meta tag names sequentially
                string GetMetaContent(params string[] propertyOrNames)
                {
                    foreach(var key in propertyOrNames)
                    {
                        var node = doc.DocumentNode.SelectSingleNode(
                            $"//meta[@property='{key}'] | //meta[@name='{key}']");
                        if(node != null)
                        {
                            var content = node.GetAttributeValue("content", string.Empty);
                            if(!string.IsNullOrWhiteSpace(content))
                            {
                                return System.Web.HttpUtility.HtmlDecode(content);
                            }
                        }
                    }
                    return string.Empty;
                }

                // 1. Extract Title(check OG, then twitter, fallback to standard <title> tag)
                string title = GetMetaContent("og:title", "twitter:title");
                if(string.IsNullOrWhiteSpace(title))
                {
                    var titleNode = doc.DocumentNode.SelectSingleNode("//title");
                    title = titleNode != null ? System.Web.HttpUtility.HtmlDecode(titleNode.InnerText) : string.Empty;
                }
                // 2. Extract Description
                string description = GetMetaContent("og:description", "twitter:description", "description");

                // 3. Extract Image
                string imageUrl = GetMetaContent("og:image", "twitter:image");

                // Resolve relative image URLs if necessary
                if(!string.IsNullOrWhiteSpace(imageUrl) && !imageUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    var baseUrl = new Uri(url);
                    imageUrl = new Uri(baseUrl, imageUrl).ToString();
                }

                // 4. Extract Site name
                string siteName = GetMetaContent("og:site_name");

                return new LinkPreviewDto(title, description, imageUrl, siteName);
            }
            catch(Exception)
            {
                return null;
            }
        }
    }
}
