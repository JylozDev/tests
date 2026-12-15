namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class CharacterSelectedWeaponInfoAnimationUpdater : IUpdater
{
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x10
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18

	public CharacterSelectedWeaponInfoAnimationUpdater(SelectedItemModel selectedItem, CharacterAnimationView animationView) { }

	public override void Update() { }

}

