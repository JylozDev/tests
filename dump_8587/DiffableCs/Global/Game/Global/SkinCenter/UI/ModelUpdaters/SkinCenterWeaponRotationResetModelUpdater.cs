namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterWeaponRotationResetModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x20
	private string _currentSkinId; //Field offset: 0x28
	private string _currentBaseId; //Field offset: 0x30

	public SkinCenterWeaponRotationResetModelUpdater(SkinCenterDialogModel dialogModel, CustomizeSceneRotationModel rotationModel) { }

	private bool IsWeaponTab(SkinCenterTab tab) { }

	public override void Update() { }

}

