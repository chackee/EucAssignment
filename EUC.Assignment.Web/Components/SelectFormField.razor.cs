using Microsoft.AspNetCore.Components;
using System.Linq.Expressions;

namespace EUC.Assignment.Web.Components;

public partial class SelectFormField<TValue> : ComponentBase
{
    [Parameter] public string Label { get; set; }
    [Parameter] public string Id { get; set; }

    [Parameter] public Expression<Func<TValue>> For { get; set; } = default!;
    [Parameter] public IEnumerable<TValue> Items { get; set; }
    [Parameter] public Func<TValue, string> ItemTextSelector { get; set; }

    [Parameter] public TValue Value { get; set; }
    [Parameter] public EventCallback<TValue> ValueChanged { get; set; }
    [Parameter] public Expression<Func<TValue>> ValueExpression { get; set; }

    [Parameter] public string CssClass { get; set; } = "mb-3";
    [Parameter] public string LabelCssClass { get; set; } = "form-label";
    [Parameter] public string SelectCssClass { get; set; } = "form-select";

    [Parameter] public bool ShowPlaceholder { get; set; } = true;
    [Parameter] public string Placeholder { get; set; } = "-- select --";
}
