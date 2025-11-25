using Microsoft.AspNetCore.Components;
using System.Linq.Expressions;

namespace EUC.Assignment.Web.Components;

public partial class CheckboxFormField : ComponentBase
{
    [Parameter] public string Label { get; set; }
    [Parameter] public string Id { get; set; }

    [Parameter] public Expression<Func<bool>> For { get; set; } = default!;

    [Parameter] public bool Value { get; set; }
    [Parameter] public EventCallback<bool> ValueChanged { get; set; }
    [Parameter] public Expression<Func<bool>> ValueExpression { get; set; }

    [Parameter] public string CssClass { get; set; } = "mb-3";
    [Parameter] public string CheckboxCssClass { get; set; } = "form-check-input";
    [Parameter] public string LabelCssClass { get; set; } = "form-check-label";
}
