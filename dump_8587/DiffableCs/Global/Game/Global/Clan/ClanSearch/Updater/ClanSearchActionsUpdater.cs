namespace Game.Global.Clan.ClanSearch.Updater;

public class ClanSearchActionsUpdater : IUpdater
{
	private const float _delay = 1; //Field offset: 0x0
	private readonly ClanSearchDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly ClanSearchDialogView _dialogView; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private ActionState _lastState; //Field offset: 0x30
	private float _delayCounter; //Field offset: 0x34

	private bool IsDelayActive
	{
		private get { } //Length: 16
	}

	public ClanSearchActionsUpdater(ClanSearchDialogModel dialogModel, ClanModel clanModel, ClanSearchDialogView dialogView, INow now) { }

	[CompilerGenerated]
	private bool <GetState>b__9_0(UserClanRequestModel r) { }

	private bool get_IsDelayActive() { }

	private ActionState GetState() { }

	public override void Update() { }

}

