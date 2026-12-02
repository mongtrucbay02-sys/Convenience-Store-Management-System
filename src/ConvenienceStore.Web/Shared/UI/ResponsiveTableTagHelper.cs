using Microsoft.AspNetCore.Razor.TagHelpers;

namespace ConvenienceStore.Web.Shared.UI;

/// <summary>A named, keyboard-scrollable region that keeps wide tables inside the page.</summary>
[HtmlTargetElement("sm-table", Attributes = "label")]
public sealed class ResponsiveTableTagHelper : TagHelper
{
    public string Label { get; set; } = "Bảng dữ liệu";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        var extraClass = output.Attributes["class"]?.Value?.ToString();
        output.Attributes.SetAttribute("class", $"table-responsive smartmart-data-table sm-table-region {extraClass}".Trim());
        output.Attributes.RemoveAll("label");
        output.Attributes.SetAttribute("role", "region");
        output.Attributes.SetAttribute("aria-label", Label);
        output.Attributes.SetAttribute("tabindex", "0");
        output.Attributes.SetAttribute("data-ui-table", "true");
    }
}
