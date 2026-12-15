namespace Game.Global.Reputation;

public class ReputationSceneCameraModelUpdater : IUpdater
{
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x10
	private readonly CustomizerViewDescription _customizerViewDescription; //Field offset: 0x18
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x20
	private readonly CharacterTemporaryModel _character; //Field offset: 0x28

	public ReputationSceneCameraModelUpdater(ReputationDialogModel dialogModel, SkinCenterModel skinCenterModel, ReputationViewModel reputationViewModel, CustomizerViewDescription customizerViewDescription) { }

	private ReputationCameraType GetCameraAType(ImprisonmentAwardItemDescription description) { }

	private ReputationCameraType GetTattooCameraType(int tattooGrade) { }

	public override void Update() { }

}

