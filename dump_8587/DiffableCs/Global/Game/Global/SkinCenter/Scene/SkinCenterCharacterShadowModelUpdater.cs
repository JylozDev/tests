namespace Game.Global.SkinCenter.Scene;

public class SkinCenterCharacterShadowModelUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly CharacterShadowModel _maleShadow; //Field offset: 0x18
	private readonly CharacterShadowModel _femaleShadow; //Field offset: 0x20
	private readonly ShadowModel _shadowModel; //Field offset: 0x28
	private CharacterSexDescription _lastSex; //Field offset: 0x30

	public SkinCenterCharacterShadowModelUpdater(ShadowModel shadowModel, CharacterShadowModel maleShadow, CharacterShadowModel femaleShadow) { }

	public override void Update() { }

}

