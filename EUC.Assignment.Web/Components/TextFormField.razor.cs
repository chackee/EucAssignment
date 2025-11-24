using Microsoft.AspNetCore.Components;
using System.Linq.Expressions;

namespace EUC.Assignment.Web.Components;

public partial class TextFormField : ComponentBase
{
    [Parameter] public string Label { get; set; }
    [Parameter] public string Id { get; set; }

    [Parameter] public Expression<Func<string>> For { get; set; } = default!;

    [Parameter] public string Value { get; set; }
    [Parameter] public EventCallback<string> ValueChanged { get; set; }
    [Parameter] public Expression<Func<string>> ValueExpression { get; set; }

    [Parameter] public string CssClass { get; set; } = "mb-3";
    [Parameter] public string LabelCssClass { get; set; } = "form-label";
    [Parameter] public string InputCssClass { get; set; } = "form-control";

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> AdditionalAttributes { get; set; }
}
