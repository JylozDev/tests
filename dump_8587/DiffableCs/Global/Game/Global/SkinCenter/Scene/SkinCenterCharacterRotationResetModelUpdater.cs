namespace Game.Global.SkinCenter.Scene;

public class SkinCenterCharacterRotationResetModelUpdater : IUpdater
{
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x10
	private readonly SkinCenterRotationView _rotateView; //Field offset: 0x18
	private WeaponBaseViewDescription _currentViewDescription; //Field offset: 0x20
	private string _currentSkinId; //Field offset: 0x28
	private string _currentBaseId; //Field offset: 0x30

	public SkinCenterCharacterRotationResetModelUpdater(CustomizeSceneRotationModel rotationModel, SkinCenterRotationView rotateView) { }

	public override void Update() { }

}

