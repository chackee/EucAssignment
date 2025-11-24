using Microsoft.AspNetCore.Components;
using System.Linq.Expressions;

namespace EUC.Assignment.Web.Components;

public partial class FormField<TValue> : ComponentBase
{
    [Parameter]
    public string Label { get; set; }

    [Parameter]
    public string Id { get; set; }

    [Parameter]
    public RenderFragment ChildContent { get; set; }

    [Parameter]
    public Expression<Func<TValue>> For { get; set; } = default!;

    [Parameter]
    public string CssClass { get; set; } = "mb-3";

    [Parameter]
    public string LabelCssClass { get; set; } = "form-label";
}
