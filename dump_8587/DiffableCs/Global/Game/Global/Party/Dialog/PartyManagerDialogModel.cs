namespace Game.Global.Party.Dialog;

public class PartyManagerDialogModel : ScreenModel
{
	[CompilerGenerated]
	private readonly TabData<PartyManagerTab> <CurrentTab>k__BackingField; //Field offset: 0x18
	public int ContextMenuCallerIndex; //Field offset: 0x20
	public PartyMemberModel SelectedMember; //Field offset: 0x28
	[CompilerGenerated]
	private readonly List<PartyMemberModel> <PartyMemberModels>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<PartyInviteModel> <PartyInviteModels>k__BackingField; //Field offset: 0x38
	public bool IsKickRequested; //Field offset: 0x40
	public bool IsMakeLeaderRequested; //Field offset: 0x41
	public bool IsInviteRequested; //Field offset: 0x42
	public bool IsLeaveRequested; //Field offset: 0x43
	public bool IsClanInviteRequested; //Field offset: 0x44

	public TabData<PartyManagerTab> CurrentTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<PartyInviteModel> PartyInviteModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<PartyMemberModel> PartyMemberModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyManagerDialogModel() { }

	[CompilerGenerated]
	public TabData<PartyManagerTab> get_CurrentTab() { }

	[CompilerGenerated]
	public List<PartyInviteModel> get_PartyInviteModels() { }

	[CompilerGenerated]
	public List<PartyMemberModel> get_PartyMemberModels() { }

}

