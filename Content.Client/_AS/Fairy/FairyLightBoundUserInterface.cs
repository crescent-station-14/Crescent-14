using Content.Client._AS.Fairy.UI;
using Content.Shared._AS.Fairy;
using Robust.Client.UserInterface;

namespace Content.Client._AS.Fairy;

public sealed class FairyLightBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
{
    private FairyLightWindow? _window;

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<FairyLightWindow>();
        _window.ColorChanged += color => SendMessage(new FairyLightColorMessage(color));
        _window.RadiusChanged += radius => SendMessage(new FairyLightRadiusMessage(radius));
        _window.EnergyChanged += energy => SendMessage(new FairyLightEnergyMessage(energy));
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        if (state is FairyLightUiState lightState)
            _window?.SetState(lightState);
    }
}
