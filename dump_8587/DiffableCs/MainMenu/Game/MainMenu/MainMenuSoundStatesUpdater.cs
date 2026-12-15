namespace Game.MainMenu;

public class MainMenuSoundStatesUpdater : IUpdater
{
	private readonly SpaceSoundModel _spaceSoundModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _skinCenterModel; //Field offset: 0x18
	private readonly ReputationDialogModel _reputationModel; //Field offset: 0x20

	public MainMenuSoundStatesUpdater(SpaceSoundModel spaceSoundModel, SkinCenterDialogModel skinCenterModel, ReputationDialogModel reputationModel) { }

	private SpaceSoundStates GetState() { }

	public override void Update() { }

}

