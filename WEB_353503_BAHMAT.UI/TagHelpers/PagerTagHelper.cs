using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;

namespace WEB_353503_BAHMAT.UI.TagHelpers
{
    [HtmlTargetElement("pager", TagStructure = TagStructure.WithoutEndTag)]
    public class PagerTagHelper : TagHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LinkGenerator _linkGenerator;

        public PagerTagHelper(IHttpContextAccessor httpContextAccessor, LinkGenerator linkGenerator)
        {
            _httpContextAccessor = httpContextAccessor;
            _linkGenerator = linkGenerator;
        }

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        [HtmlAttributeName("current-page")]
        public int CurrentPage { get; set; } = 1;

        [HtmlAttributeName("total-pages")]
        public int TotalPages { get; set; } = 1;

        [HtmlAttributeName("category")]
        public string? Category { get; set; }

        [HtmlAttributeName("admin")]
        public bool Admin { get; set; } = false;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "nav";
            output.Attributes.SetAttribute("aria-label", "Page navigation");
            output.TagMode = TagMode.StartTagAndEndTag;

            var ul = new TagBuilder("ul");
            ul.AddCssClass("pagination");
            ul.AddCssClass("justify-content-center");

            // Кнопка "Предыдущая"
            var prevLi = new TagBuilder("li");
            prevLi.AddCssClass("page-item");
            if (CurrentPage == 1)
            {
                prevLi.AddCssClass("disabled");
            }

            var prevLink = new TagBuilder("a");
            prevLink.AddCssClass("page-link");
            prevLink.Attributes.Add("aria-label", "Previous");
            prevLink.InnerHtml.AppendHtml("&lt;&lt;");

            if (CurrentPage > 1)
            {
                var prevPage = CurrentPage - 1;
                prevLink.Attributes.Add("href", GenerateUrl(prevPage));
            }
            else
            {
                prevLink.Attributes.Add("href", "#");
            }

            prevLi.InnerHtml.AppendHtml(prevLink);
            ul.InnerHtml.AppendHtml(prevLi);

            // Номера страниц
            for (int i = 1; i <= TotalPages; i++)
            {
                var pageLi = new TagBuilder("li");
                pageLi.AddCssClass("page-item");
                if (i == CurrentPage)
                {
                    pageLi.AddCssClass("active");
                }

                var pageLink = new TagBuilder("a");
                pageLink.AddCssClass("page-link");
                pageLink.Attributes.Add("href", GenerateUrl(i));
                pageLink.InnerHtml.AppendHtml(i.ToString());

                pageLi.InnerHtml.AppendHtml(pageLink);
                ul.InnerHtml.AppendHtml(pageLi);
            }

            // Кнопка "Следующая"
            var nextLi = new TagBuilder("li");
            nextLi.AddCssClass("page-item");
            if (CurrentPage == TotalPages)
            {
                nextLi.AddCssClass("disabled");
            }

            var nextLink = new TagBuilder("a");
            nextLink.AddCssClass("page-link");
            nextLink.Attributes.Add("aria-label", "Next");
            nextLink.InnerHtml.AppendHtml("&gt;&gt;");

            if (CurrentPage < TotalPages)
            {
                var nextPage = CurrentPage + 1;
                nextLink.Attributes.Add("href", GenerateUrl(nextPage));
            }
            else
            {
                nextLink.Attributes.Add("href", "#");
            }

            nextLi.InnerHtml.AppendHtml(nextLink);
            ul.InnerHtml.AppendHtml(nextLi);

            output.Content.AppendHtml(ul);
        }

        private string GenerateUrl(int pageNo)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                return "#";
            }

            if (Admin)
            {
                // Для админ-панели используем GetPathByPage
                var routeValues = new RouteValueDictionary
                {
                    { "pageNo", pageNo }
                };

                var path = _linkGenerator.GetPathByPage(
                    httpContext,
                    "/Admin/ElectronicsPage/Index",
                    values: routeValues);
                return path ?? "#";
            }
            else
            {
                // Для обычных страниц используем GetPathByAction
                var routeValues = new RouteValueDictionary
                {
                    { "pageNo", pageNo }
                };

                if (!string.IsNullOrEmpty(Category))
                {
                    routeValues.Add("category", Category);
                }

                var path = _linkGenerator.GetPathByAction(
                    httpContext,
                    "Index",
                    "Product",
                    routeValues);
                return path ?? "#";
            }
        }
    }
}

