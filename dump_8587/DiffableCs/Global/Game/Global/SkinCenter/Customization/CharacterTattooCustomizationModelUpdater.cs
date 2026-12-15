namespace Game.Global.SkinCenter.Customization;

public class CharacterTattooCustomizationModelUpdater : IUpdater
{
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x10
	private readonly CharacterCustomizationModel _characterCustomizationModel; //Field offset: 0x18
	private TattooDescription _tattooDescription; //Field offset: 0x20
	private int _tattooGradeIndex; //Field offset: 0x28

	public CharacterTattooCustomizationModelUpdater(ICustomizationModel customizationModel, CharacterCustomizationModel characterCustomizationModel) { }

	public override void Update() { }

}

