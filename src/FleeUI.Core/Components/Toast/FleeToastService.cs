using FleeUI.Core.Components.Common;

namespace FleeUI.Core.Components.Toast
{
    public sealed class FleeToast
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string? Title { get; init; }
        public string? Description { get; init; }
        public AlertVariant Variant { get; init; } = AlertVariant.Default;
        public TimeSpan Duration { get; init; } = TimeSpan.FromSeconds(4);
    }

    public sealed class FleeToastService
    {
        private readonly List<FleeToast> _toasts = new();
        public IReadOnlyList<FleeToast> Toasts => _toasts;
        public event Action? OnChange;

        public void Show(FleeToast toast)
        {
            _toasts.Add(toast);
            OnChange?.Invoke();
            _ = AutoDismiss(toast);
        }

        public void Show(string title, string? description = null, AlertVariant variant = AlertVariant.Default)
            => Show(new FleeToast { Title = title, Description = description, Variant = variant });

        public void Dismiss(Guid id)
        {
            _toasts.RemoveAll(t => t.Id == id);
            OnChange?.Invoke();
        }

        private async Task AutoDismiss(FleeToast toast)
        {
            await Task.Delay(toast.Duration);
            Dismiss(toast.Id);
        }
    }
}
