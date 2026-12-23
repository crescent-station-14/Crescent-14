using Content.Shared.Actions;
using Robust.Shared.Serialization;

namespace Content.Shared._AS.Fairy;

[Serializable, NetSerializable]
public enum FairyLightUiKey : byte
{
    Key,
}

[Serializable, NetSerializable]
public sealed class FairyLightUiState(Color color, float radius, float energy) : BoundUserInterfaceState
{
    public Color Color { get; } = color;
    public float Radius { get; } = radius;
    public float Energy { get; } = energy;
}

[Serializable, NetSerializable]
public sealed class FairyLightColorMessage(Color color) : BoundUserInterfaceMessage
{
    public Color Color { get; } = color;
}

[Serializable, NetSerializable]
public sealed class FairyLightRadiusMessage(float radius) : BoundUserInterfaceMessage
{
    public float Radius { get; } = radius;
}

[Serializable, NetSerializable]
public sealed class FairyLightEnergyMessage(float energy) : BoundUserInterfaceMessage
{
    public float Energy { get; } = energy;
}

public sealed partial class FairyLightOpenActionEvent : InstantActionEvent;
