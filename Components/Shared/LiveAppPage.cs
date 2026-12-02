using Microsoft.AspNetCore.Components;
using SocialStreakReminder.Data;

namespace SocialStreakReminder.Components.Shared;

public abstract class LiveAppPage : ComponentBase, IDisposable
{
    [Inject] protected StreakStore Store { get; set; } = default!;

    protected override void OnInitialized() => Store.Changed += StoreChanged;

    private void StoreChanged() => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Store.Changed -= StoreChanged;
}
