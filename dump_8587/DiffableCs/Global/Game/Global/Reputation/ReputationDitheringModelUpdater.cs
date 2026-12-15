namespace Game.Global.Reputation;

public class ReputationDitheringModelUpdater : IUpdater
{
	private readonly ReputationSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private CharacterSexDescription _lastSex; //Field offset: 0x18

	public ReputationDitheringModelUpdater(ReputationDialogModel dialogModel) { }

	public override void Update() { }

}

