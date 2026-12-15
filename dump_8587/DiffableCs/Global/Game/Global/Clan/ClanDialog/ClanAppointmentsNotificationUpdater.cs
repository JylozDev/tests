namespace Game.Global.Clan.ClanDialog;

public class ClanAppointmentsNotificationUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly TabView<ClanTabs> _tabView; //Field offset: 0x28
	private bool _isVisible; //Field offset: 0x30

	public ClanAppointmentsNotificationUpdater(ClanModel clanModel, ClanDialogModel dialogModel, INow now, TabView<ClanTabs> tabView) { }

	private bool GetIsActive(long now) { }

	public override void Update() { }

}

