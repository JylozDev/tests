namespace Game.Battle.EntityModel.BattleCharacter.Equipment;

public class UseReloadWeapon
{
	private readonly INow _now; //Field offset: 0x10
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x18

	public UseReloadWeapon(INow now, BattleCharacterModel battleCharacterModel) { }

	public bool CheckContext(IItemMoveContext from, IItemMoveContext to) { }

	public bool CheckRequirement(IItemMoveContext fromContext, IItemMoveContext toContext) { }

	public IItemMoveContext GetAmmoMoveContext(IItemMoveContext weaponMoveContext) { }

}

