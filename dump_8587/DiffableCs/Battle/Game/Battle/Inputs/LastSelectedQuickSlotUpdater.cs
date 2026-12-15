namespace Game.Battle.Inputs;

public class LastSelectedQuickSlotUpdater : IUpdater
{
	private readonly SelectedQuickSlotModel _selected; //Field offset: 0x10
	private readonly QuickSlotsInputModel _quickSlotsInput; //Field offset: 0x18

	public LastSelectedQuickSlotUpdater(SelectedQuickSlotModel selected, QuickSlotsInputModel quickSlotsInput) { }

	public override void Update() { }

}

