namespace Game.Global.Sounds;

public class SoundStateModelUpdater : IUpdater
{
	private readonly SpaceSoundModel _spaceSoundModel; //Field offset: 0x10
	private readonly IScreenModel _skinCenterModel; //Field offset: 0x18
	private readonly IScreenModel _reputationModel; //Field offset: 0x20
	private readonly IScreenModel _sideMenuModel; //Field offset: 0x28
	private readonly SpaceSoundStates _defaultState; //Field offset: 0x30
	private readonly SpaceStatesViewDescription _spaceStatesViewDescription; //Field offset: 0x38

	public SoundStateModelUpdater(SpaceSoundModel spaceSoundModel, SkinCenterDialogModel skinCenterModel, ReputationDialogModel reputationModel, IScreenModel sideMenuModel, SpaceSoundStates defaultState) { }

	protected override SpaceSoundStates GetDefaultState() { }

	private SpaceSoundStates GetState() { }

	public override void Update() { }

}

