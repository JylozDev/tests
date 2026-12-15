namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterVehicleRotationResetModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x18
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x20
	private string _selectedVehicleId; //Field offset: 0x28

	public SkinCenterVehicleRotationResetModelUpdater(SkinCenterDialogModel dialogModel, CustomizeSceneRotationModel rotationModel) { }

	private string GetPackPreviewVehicleId() { }

	public override void Update() { }

}

