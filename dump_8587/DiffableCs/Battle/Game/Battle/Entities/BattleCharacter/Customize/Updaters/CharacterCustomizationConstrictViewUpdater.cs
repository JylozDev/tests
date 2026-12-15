namespace Game.Battle.Entities.BattleCharacter.Customize.Updaters;

public class CharacterCustomizationConstrictViewUpdater : IUpdater
{
	private readonly CharacterCustomizationModel _characterCustomizationModel; //Field offset: 0x10
	private readonly CharacterCustomizationView _customizationView; //Field offset: 0x18

	public CharacterCustomizationConstrictViewUpdater(CharacterCustomizationModel characterCustomizationModel, CharacterCustomizationView customizationView) { }

	public override void Update() { }

}

