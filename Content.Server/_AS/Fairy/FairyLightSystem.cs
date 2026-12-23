using Content.Shared._AS.Fairy;
using Content.Shared.Actions;
using Robust.Server.GameObjects;

namespace Content.Server._AS.Fairy;

public sealed partial class FairyLightSystem : EntitySystem
{
    private const string ActionPrototype = "ActionFairyLight";
    private const float MinRadius = 1f;
    private const float MaxRadius = 2f;
    private const float MaxEnergy = 10f;

    [Dependency] private SharedActionsSystem _actions = null!;
    [Dependency] private UserInterfaceSystem _ui = null!;
    [Dependency] private PointLightSystem _lights = null!;

    public override void Initialize()
    {
        SubscribeLocalEvent<FairyLightActionComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<FairyLightActionComponent, FairyLightOpenActionEvent>(OnOpenAction);
        SubscribeLocalEvent<FairyLightActionComponent, FairyLightColorMessage>(OnColorMessage);
        SubscribeLocalEvent<FairyLightActionComponent, FairyLightRadiusMessage>(OnRadiusMessage);
        SubscribeLocalEvent<FairyLightActionComponent, FairyLightEnergyMessage>(OnEnergyMessage);
        SubscribeLocalEvent<FairyLightActionComponent, BoundUIOpenedEvent>(OnUiOpened);
    }

    private void OnStartup(Entity<FairyLightActionComponent> ent, ref ComponentStartup args)
    {
        _actions.AddAction(ent.Owner, ActionPrototype);
        var ui = EnsureComp<UserInterfaceComponent>(ent);
        _ui.SetUi((ent.Owner, ui), FairyLightUiKey.Key, new InterfaceData("FairyLightBoundUserInterface"));
    }

    private void OnOpenAction(Entity<FairyLightActionComponent> ent, ref FairyLightOpenActionEvent args)
    {
        _ui.OpenUi(ent.Owner, FairyLightUiKey.Key, ent.Owner);
    }

    private void OnColorMessage(Entity<FairyLightActionComponent> ent, ref FairyLightColorMessage args)
    {
        if (!IsOwner(ent.Owner, args.Actor) || !TryComp<PointLightComponent>(ent.Owner, out var light))
            return;

        _lights.SetColor(ent.Owner, args.Color, light);
    }

    private void OnRadiusMessage(Entity<FairyLightActionComponent> ent, ref FairyLightRadiusMessage args)
    {
        if (!IsOwner(ent.Owner, args.Actor) || !TryComp<PointLightComponent>(ent.Owner, out var light))
            return;

        _lights.SetRadius(ent.Owner, Math.Clamp(MathF.Round(args.Radius, 2), MinRadius, MaxRadius), light);
        UpdateUi(ent);
    }

    private void OnEnergyMessage(Entity<FairyLightActionComponent> ent, ref FairyLightEnergyMessage args)
    {
        if (!IsOwner(ent.Owner, args.Actor) || !TryComp<PointLightComponent>(ent.Owner, out var light))
            return;

        _lights.SetEnergy(ent.Owner, Math.Clamp(MathF.Round(args.Energy, 2), 0f, MaxEnergy), light);
        UpdateUi(ent);
    }

    private void OnUiOpened(Entity<FairyLightActionComponent> ent, ref BoundUIOpenedEvent args)
    {
        UpdateUi(ent);
    }

    private void UpdateUi(Entity<FairyLightActionComponent> ent)
    {
        if (!TryComp<PointLightComponent>(ent.Owner, out var light))
            return;

        _ui.SetUiState(ent.Owner, FairyLightUiKey.Key, new FairyLightUiState(light.Color, light.Radius, light.Energy));
    }

    private bool IsOwner(EntityUid owner, EntityUid actor) => owner == actor;
}
