namespace Game.Global.Clan;

public class ClanRankPermissionGuardUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly Func<ClanRankDescription, Boolean> _hasPermission; //Field offset: 0x18
	private readonly IScreenModel _screen; //Field offset: 0x20
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x28
	private readonly LocalizedString _notification; //Field offset: 0x30
	private ClanRankDescription _lastRank; //Field offset: 0x38

	public ClanRankPermissionGuardUpdater(ClanModel clanModel, Func<ClanRankDescription, Boolean> hasPermission, IScreenModel screen, PersonalNotificationModel notificationModel, LocalizedString notification) { }

	public override void Update() { }

}

