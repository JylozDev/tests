namespace Game.Global.SkinCenter.Scene;

public class SkinCenterWeaponZoomCameraViewUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly WeaponBaseViewDescriptions _baseViewDescriptions; //Field offset: 0x20
	private readonly SkinCenterWeaponZoomCamerasView _weaponZoomCameras; //Field offset: 0x28
	private readonly SkinCenterWeaponZoomCamerasView _packPreviewWeaponZoomCameras; //Field offset: 0x30
	private readonly SkinCenterWeaponZoomCamerasView _battlePassPreviewWeaponZoomCameras; //Field offset: 0x38
	private string _currentId; //Field offset: 0x40
	private SkinCenterWeaponZoomCamerasView _currentZoomCameras; //Field offset: 0x48
	private WeaponBaseViewDescription _lastViewDescription; //Field offset: 0x50
	private WeaponBaseViewDescription _currentViewDescription; //Field offset: 0x58
	private bool _enableAnimation; //Field offset: 0x60
	private float _zoomOutDistance; //Field offset: 0x64
	private float _zoomInDistance; //Field offset: 0x68
	private float _toZoomInDistance; //Field offset: 0x6C
	private float _toZoomOutDistance; //Field offset: 0x70

	public SkinCenterWeaponZoomCameraViewUpdater(SkinCenterDialogModel dialogModel, WeaponBaseViewDescriptions baseViewDescriptions, SkinCenterWeaponZoomCamerasView weaponZoomCameras, SkinCenterWeaponZoomCamerasView packPreviewWeaponZoomCameras, SkinCenterWeaponZoomCamerasView battlePassPreviewWeaponZoomCameras) { }

	private void AnimateZoomDistances() { }

	private void RecalculateZoomValues(string currentBaseId, bool isSameZoomCameras) { }

	public override void Update() { }

	private void UpdateZoomValues(string currentBaseId, SkinCenterWeaponZoomCamerasView zoomCameras) { }

}

