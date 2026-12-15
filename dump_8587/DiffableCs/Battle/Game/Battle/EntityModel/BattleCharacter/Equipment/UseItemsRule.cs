namespace Game.Battle.EntityModel.BattleCharacter.Equipment;

public class UseItemsRule
{
	private readonly UseItemModel _useItemModel; //Field offset: 0x10
	private readonly UseReloadWeapon _reload; //Field offset: 0x18
	private readonly UsePlate _usePlate; //Field offset: 0x20
	private readonly SingleUseItem _singleUseItem; //Field offset: 0x28
	private readonly BattleCharacterModel _player; //Field offset: 0x30
	private readonly EquipSlotsDelaysModel _equipSlotsDelaysModel; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly EquipItemMoveContext _vestMoveContext; //Field offset: 0x48

	public UseItemsRule(UseItemModel useItemModel, UseReloadWeapon useReloadWeapon, UsePlate usePlateRule, SingleUseItem singleUseItemRule, BattleCharacterModel player, EquipSlotsDelaysModel equipSlotsDelaysModel, INow now) { }

	public bool Apply(IItemMoveContext from, IItemMoveContext to) { }

	public bool CheckContext(IItemMoveContext from, IItemMoveContext to) { }

	public bool CheckRequirement(IItemMoveContext from, IItemMoveContext to) { }

	private bool IsEquipSlotDelayActive(IItemMoveContext to) { }

	public void Use(IItemMoveContext from) { }

}

