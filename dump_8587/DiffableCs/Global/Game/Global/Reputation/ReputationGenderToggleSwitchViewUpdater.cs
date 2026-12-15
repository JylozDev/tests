namespace Game.Global.Reputation;

public class ReputationGenderToggleSwitchViewUpdater : IUpdater
{
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x10
	private readonly SkinCenterGenderToggleSwitchView _view; //Field offset: 0x18

	public ReputationGenderToggleSwitchViewUpdater(ReputationDialogModel dialogModel, SkinCenterGenderToggleSwitchView view) { }

	private int GetState() { }

	private void SetStateNoAnim() { }

	public override void Update() { }

}

