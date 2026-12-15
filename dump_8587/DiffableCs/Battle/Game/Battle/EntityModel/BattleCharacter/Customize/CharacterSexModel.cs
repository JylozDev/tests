namespace Game.Battle.EntityModel.BattleCharacter.Customize;

public class CharacterSexModel
{
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x10

	public CharacterSexDescription Sex
	{
		 get { } //Length: 144
	}

	public CharacterSexModel(ICustomizationModel customizationModel) { }

	public CharacterSexDescription get_Sex() { }

}

