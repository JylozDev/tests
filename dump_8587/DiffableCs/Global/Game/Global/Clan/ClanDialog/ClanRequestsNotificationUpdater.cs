namespace Game.Global.Clan.ClanDialog;

public class ClanRequestsNotificationUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x18
	private readonly GameObject[] _views; //Field offset: 0x20
	private bool _isVisible; //Field offset: 0x28

	public ClanRequestsNotificationUpdater(ClanModel clanModel, ClanDialogModel dialogModel, GameObject[] views) { }

	[CompilerGenerated]
	private bool <GetIsVisible>b__6_0(ClanRequestModel request) { }

	private bool GetIsVisible() { }

	public override void Update() { }

}

