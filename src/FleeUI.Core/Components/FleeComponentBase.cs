using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace FleeUI.Core.Components
{
    public abstract class FleeComponentBase:ComponentBase
    {
        [Parameter]
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        [Parameter]
        public string? Name { get; set; }

        [Parameter]
        public string? ClassName { get; set; }

        [Parameter]
        public string? Style { get; set; }

        [Inject]
        public IJSRuntime? JSRuntime { get; set; }

    }
}
