namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterToReputationUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly ReputationDialogModel _reputationDialogModel; //Field offset: 0x20
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x28
	private readonly SkinCenterConfirmModel _confirmModel; //Field offset: 0x30
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x38

	public SkinCenterToReputationUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterModel skinCenterModel) { }

	private void OnToReputation() { }

	public override void Update() { }

}

