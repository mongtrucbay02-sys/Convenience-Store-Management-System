using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace ConvenienceStore.Web.Shared.UI;

/// <summary>Pairs a visible label with a control while leaving model binding to MVC.</summary>
[HtmlTargetElement("sm-field", Attributes = "label,input-id")]
public sealed class FormFieldTagHelper : TagHelper
{
    public string Label { get; set; } = "";

    [HtmlAttributeName("input-id")]
    public string InputId { get; set; } = "";

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var child = await output.GetChildContentAsync();
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        var extraClass = output.Attributes["class"]?.Value?.ToString();
        output.Attributes.SetAttribute("class", $"sm-field {extraClass}".Trim());
        output.Attributes.RemoveAll("label");
        output.Attributes.RemoveAll("input-id");
        var label = new TagBuilder("label");
        label.AddCssClass("form-label");
        label.Attributes["for"] = InputId;
        label.InnerHtml.Append(Label);
        output.Content.AppendHtml(label).AppendHtml(child);
    }
}
