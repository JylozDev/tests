namespace Game.Battle.EntityModel.BattleCharacter.Equipment;

public class UsePlate
{
	private readonly INow _now; //Field offset: 0x10
	private readonly BattleCharacterModel _player; //Field offset: 0x18
	private readonly EquipItemMoveContext _vestMoveContext; //Field offset: 0x20

	public UsePlate(BattleCharacterModel player, INow now) { }

	public bool CheckContext(IItemMoveContext from, IItemMoveContext to) { }

	public bool CheckRequirement(IItemMoveContext from, IItemMoveContext to) { }

	public bool CheckRequirementForEquip(IItemMoveContext from) { }

	public bool CheckUseItemContext(IItemMoveContext from) { }

}

