namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class CharacterUseItemModelUpdater : IUpdater
{
	private readonly CharacterUseItemModel _useItemModel; //Field offset: 0x10
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly ItemInHandsModel _itemInHandsModel; //Field offset: 0x28
	private readonly SelectedQuickSlotModel _selectedQuickSlotModel; //Field offset: 0x30
	private readonly QuickSlotsModel _quickSlotsModel; //Field offset: 0x38
	private bool _isInCast; //Field offset: 0x40
	private long _startTs; //Field offset: 0x48

	public CharacterUseItemModelUpdater(CharacterUseItemModel useItemModel, ItemActionProcessModel itemActionProcessModel, INow now, ItemInHandsModel itemInHandsModel) { }

	public override void Update() { }

}

