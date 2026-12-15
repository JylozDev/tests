namespace Game.Battle.Inputs.Updaters.Keyboard;

public class ScrollWeaponAndItemsInputUpdater : IUpdater
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "input"})]
	private readonly List<ValueTuple`2<QuickSlotDescription, InputModel>> _quickSlotsList; //Field offset: 0x10
	private readonly InputAction _actionsPrevItem; //Field offset: 0x18
	private readonly InputAction _actionsNextItem; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly PreferredTargetModel _preferredTargetModel; //Field offset: 0x30

	public ScrollWeaponAndItemsInputUpdater(QuickSlotsInputModel quickSlotsInputModel, InputAction actionsPrevItem, InputAction actionsNextItem, BattleModel battleModel) { }

	private void ScrollInput(int direction, QuickSlotsModel quickSlotsModel, QuickSlotDescription selectedSlot) { }

	public override void Update() { }

}

