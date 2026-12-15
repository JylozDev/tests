namespace Game.Global.SkinCenter.CharacterShadow;

public class CharacterShadowViewUpdater : IUpdater
{
	private readonly CharacterShadowModel _characterShadowModel; //Field offset: 0x10
	private readonly Func<ICustomizationCharacterView> _getCharacterShadowView; //Field offset: 0x18
	private ICustomizationCharacterView _oldCustomizationCharacterView; //Field offset: 0x20
	private ShadowCastingMode _oldShadowCastingMode; //Field offset: 0x28

	public CharacterShadowViewUpdater(CharacterShadowModel characterShadowModel, Func<ICustomizationCharacterView> getCharacterShadowView) { }

	public override void Update() { }

}

