namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterCrateRotationResetModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x18
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x20
	private Nullable<BattlePassRewardId> _selectedReward; //Field offset: 0x28

	public SkinCenterCrateRotationResetModelUpdater(SkinCenterDialogModel dialogModel, CustomizeSceneRotationModel rotationModel) { }

	private Nullable<BattlePassRewardId> GetCrateReward() { }

	public override void Update() { }

}

