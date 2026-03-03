using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ComponentsLibrary;
public partial class TemplatedDialog
{
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string Title { get; set; } = string.Empty;
    [Parameter] public string ModalId { get; set; } = string.Empty;
    [Parameter] public EventCallback OnHideModal { get; set; }
    [Parameter] public bool Show { get; set; }

    // Used to control when to call JS interop to show/hide the modal
    private bool _lastShow;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_lastShow != Show)
        {
            // Only call JS interop when the value changes (and only after real rendering)
            if (Show)
                await JSRuntime.InvokeVoidAsync("modalInterop.showModal", ModalId);
            else
                await JSRuntime.InvokeVoidAsync("modalInterop.hideModal", ModalId);

            _lastShow = Show;
        }
    }

    private async Task OnCloseClicked()
    {
        // Notifies the parent to update its Show flag and close the modal
        await OnHideModal.InvokeAsync();
    }
}
