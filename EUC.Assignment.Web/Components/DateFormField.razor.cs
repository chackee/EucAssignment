using Microsoft.AspNetCore.Components;
using System.Linq.Expressions;

namespace EUC.Assignment.Web.Components;

public partial class DateFormField : ComponentBase
{
    [Parameter] public string Label { get; set; }
    [Parameter] public string Id { get; set; }

    [Parameter] public Expression<Func<DateOnly?>> For { get; set; } = default!;

    [Parameter] public DateOnly? Value { get; set; }
    [Parameter] public EventCallback<DateOnly?> ValueChanged { get; set; }
    [Parameter] public Expression<Func<DateOnly?>> ValueExpression { get; set; }

    [Parameter] public string LabelCssClass { get; set; } = "form-label";
    [Parameter] public string CssClass { get; set; } = "mb-3";
    [Parameter] public string DateCssClass { get; set; } = "form-control";
}
