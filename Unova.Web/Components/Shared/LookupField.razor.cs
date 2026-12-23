using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Unova.Web.Services;

namespace Unova.Web.Components.Shared;

public partial class LookupField
{
    [Parameter] public int Value { get; set; }
    [Parameter] public EventCallback<int> ValueChanged { get; set; }
    [Parameter] public Expression<Func<int>>? For { get; set; }
    [Parameter, EditorRequired] public IReadOnlyDictionary<int, string> Options { get; set; } = default!;
    [Parameter] public string? Label { get; set; }
    [Parameter] public string? Class { get; set; }
    [Parameter] public bool Clearable { get; set; }

    private Task<IEnumerable<int>> Search(string? text, CancellationToken token) =>
        Task.FromResult(Options.Where(x => TextSearch.Matches(x.Value, text)).OrderBy(x => x.Value).Select(x => x.Key));
}
