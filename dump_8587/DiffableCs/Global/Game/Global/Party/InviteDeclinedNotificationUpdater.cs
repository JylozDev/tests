namespace Game.Global.Party;

public class InviteDeclinedNotificationUpdater : IUpdater
{
	private enum PartyState : int
	{
		NoParty = 0,
		AloneInParty = 1,
		HaveTeammates = 2,
	}

	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x18
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x20
	private readonly Dictionary<Int64, String> _cachedInvites; //Field offset: 0x28
	private PartyState _lastFramePartyState; //Field offset: 0x30

	public InviteDeclinedNotificationUpdater(PartyModel partyModel, PersonalNotificationModel notificationModel, PartyLocalization partyLocalization) { }

	private void CacheActualInvites() { }

	private void ClearCachedInvites() { }

	private void ShowDeclinedInviteNotifications() { }

	public override void Update() { }

}

