namespace Game.Battle.Entities.BattleCharacter.ChangeCopEquip;

public class CharacterChangeCopEquipSkinModelUpdater : IUpdater
{
	private readonly CharacterCustomizationModel _currentCustomizationModel; //Field offset: 0x10
	private readonly CopCustomizeModel _copCustomizeModel; //Field offset: 0x18
	private CopCustomizeDescription _copCustomize; //Field offset: 0x20

	public CharacterChangeCopEquipSkinModelUpdater(CharacterCustomizationModel currentCustomizationModel, CopCustomizeModel copCustomizeModel) { }

	public override void Update() { }

}

