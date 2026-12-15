namespace Game.Global.Sounds;

public class BattleSoundStateModelUpdater : SoundStateModelUpdater
{
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x40
	private readonly IScreenModel _rouletteDialogModel; //Field offset: 0x48

	public BattleSoundStateModelUpdater(SpaceSoundModel spaceSoundModel, SkinCenterDialogModel skinCenterModel, ReputationDialogModel reputationModel, IScreenModel sideMenuModel, ClanBattleModel clanBattleModel, IScreenModel rouletteDialogModel, SpaceSoundStates defaultState) { }

	protected virtual SpaceSoundStates GetDefaultState() { }

}

