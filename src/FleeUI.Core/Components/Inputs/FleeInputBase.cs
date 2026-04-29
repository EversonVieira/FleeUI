using Microsoft.AspNetCore.Components;

namespace FleeUI.Core.Components.Inputs
{
    public abstract class FleeInputBase<T> : FleeComponentBase
    {
        [Parameter]
        public string? Label { get; set; }

        [Parameter]
        public string? Placeholder { get; set; }

        [Parameter]
        public bool Disabled { get; set; }

        [Parameter]
        public bool ReadOnly { get; set; }

        [Parameter]
        public T? Value { get; set; }

        [Parameter]
        public EventCallback<T?> ValueChanged { get; set; }

        protected async Task OnValueChanged(ChangeEventArgs e)
        {
            var raw = e.Value?.ToString();
            T? parsed = ConvertValue(raw);
            Value = parsed;
            await ValueChanged.InvokeAsync(parsed);
        }

        protected virtual T? ConvertValue(string? raw) => default;

        protected string InputBaseClass =>
            "flex h-9 w-full rounded-md border border-input bg-transparent px-3 py-1 text-sm shadow-sm " +
            "transition-colors placeholder:text-muted-foreground " +
            "focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring " +
            "disabled:cursor-not-allowed disabled:opacity-50";
    }
}
