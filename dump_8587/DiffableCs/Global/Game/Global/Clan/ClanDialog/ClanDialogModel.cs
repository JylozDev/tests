namespace Game.Global.Clan.ClanDialog;

public class ClanDialogModel : ScreenModel
{
	[CompilerGenerated]
	private bool <NeedOpenIfClanCreated>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TabData<ClanTabs> <CurrentTab>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TabData<ClanMembersTabs> <CurrentMembersTab>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ClanMemberSlotDescription <SelectedParticipant>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsAnnouncementEdit>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private long <ClanRequestsLastViewedTs>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private long <LastAppointmentsTabClicked>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private long <LastProtectionTabClicked>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private ProtectionContext <LastShowdownsClickedProtectionContext>k__BackingField; //Field offset: 0x58

	public long ClanRequestsLastViewedTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TabData<ClanMembersTabs> CurrentMembersTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TabData<ClanTabs> CurrentTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsAnnouncementEdit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long LastAppointmentsTabClicked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long LastProtectionTabClicked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ProtectionContext LastShowdownsClickedProtectionContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool NeedOpenIfClanCreated
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ClanMemberSlotDescription SelectedParticipant
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanDialogModel() { }

	public void ClearOnClose() { }

	public void ClearOnCloseOrTabChange() { }

	[CompilerGenerated]
	public long get_ClanRequestsLastViewedTs() { }

	[CompilerGenerated]
	public TabData<ClanMembersTabs> get_CurrentMembersTab() { }

	[CompilerGenerated]
	public TabData<ClanTabs> get_CurrentTab() { }

	[CompilerGenerated]
	public bool get_IsAnnouncementEdit() { }

	[CompilerGenerated]
	public long get_LastAppointmentsTabClicked() { }

	[CompilerGenerated]
	public long get_LastProtectionTabClicked() { }

	[CompilerGenerated]
	public ProtectionContext get_LastShowdownsClickedProtectionContext() { }

	[CompilerGenerated]
	public bool get_NeedOpenIfClanCreated() { }

	[CompilerGenerated]
	public ClanMemberSlotDescription get_SelectedParticipant() { }

	[CompilerGenerated]
	public void set_ClanRequestsLastViewedTs(long value) { }

	[CompilerGenerated]
	public void set_IsAnnouncementEdit(bool value) { }

	[CompilerGenerated]
	public void set_LastAppointmentsTabClicked(long value) { }

	[CompilerGenerated]
	public void set_LastProtectionTabClicked(long value) { }

	[CompilerGenerated]
	public void set_LastShowdownsClickedProtectionContext(ProtectionContext value) { }

	[CompilerGenerated]
	public void set_NeedOpenIfClanCreated(bool value) { }

	[CompilerGenerated]
	public void set_SelectedParticipant(ClanMemberSlotDescription value) { }

}

