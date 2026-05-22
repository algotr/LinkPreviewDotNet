namespace LinkPreview.Services;

using HtmlAgilityPack;
using System.Net.Http;

public interface ILinkPreviewService
{
    Task<LinkPreviewDto?> GetPreviewAsync(string url);
}
