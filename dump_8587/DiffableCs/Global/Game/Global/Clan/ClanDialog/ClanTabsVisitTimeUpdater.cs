namespace Game.Global.Clan.ClanDialog;

public class ClanTabsVisitTimeUpdater : IUpdater
{
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x10
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private Nullable<ClanTabs> _tab; //Field offset: 0x28
	private Nullable<ClanMembersTabs> _membersTab; //Field offset: 0x30

	public ClanTabsVisitTimeUpdater(ClanDialogModel dialogModel, PlayerPrefsModel playerPrefsModel, INow now, IRegisterDisposable registerDisposable) { }

	private void TryUpdateAppointmentsClickTs(ClanTabs currentTab) { }

	private void TryUpdateProtectionClickTs(ClanTabs currentTab) { }

	private void TryUpdateRequestsClickTs() { }

	private void TryUpdateRequestsClickTs(ClanTabs currentTab, ClanMembersTabs currentMembersTab) { }

	public override void Update() { }

	private void UpdateTimestamps(ClanTabs currentTab, ClanMembersTabs currentMembersTab) { }

}

