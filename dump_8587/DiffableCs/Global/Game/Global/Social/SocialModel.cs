namespace Game.Global.Social;

public class SocialModel
{
	internal enum PermittedSocialGroups : int
	{
		All = 0,
		Nobody = 1,
	}

	private readonly IPrimitiveData<PrivateChatFilterDescription> _privateChatAvailable; //Field offset: 0x10
	[CompilerGenerated]
	private bool <AutoApplyEnterToLocationInvite>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <AutoApplyBecomeRobberInvite>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private bool <AutoApplyPoliceReinforcementInvite>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	private PermittedSocialGroups <FriendRequests>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private PermittedSocialGroups <InvitationsToTheGroup>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private PermittedSocialGroups <InvitationsToTheClan>k__BackingField; //Field offset: 0x24

	public bool AutoApplyBecomeRobberInvite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AutoApplyEnterToLocationInvite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AutoApplyPoliceReinforcementInvite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PermittedSocialGroups FriendRequests
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PermittedSocialGroups InvitationsToTheClan
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PermittedSocialGroups InvitationsToTheGroup
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PrivateChatFilterDescription PrivateChatAvailable
	{
		 get { } //Length: 181
	}

	public SocialModel(IPrimitiveData<PrivateChatFilterDescription> privateChatAvailable) { }

	[CompilerGenerated]
	public bool get_AutoApplyBecomeRobberInvite() { }

	[CompilerGenerated]
	public bool get_AutoApplyEnterToLocationInvite() { }

	[CompilerGenerated]
	public bool get_AutoApplyPoliceReinforcementInvite() { }

	[CompilerGenerated]
	public PermittedSocialGroups get_FriendRequests() { }

	[CompilerGenerated]
	public PermittedSocialGroups get_InvitationsToTheClan() { }

	[CompilerGenerated]
	public PermittedSocialGroups get_InvitationsToTheGroup() { }

	public PrivateChatFilterDescription get_PrivateChatAvailable() { }

	[CompilerGenerated]
	public void set_AutoApplyBecomeRobberInvite(bool value) { }

	[CompilerGenerated]
	public void set_AutoApplyEnterToLocationInvite(bool value) { }

	[CompilerGenerated]
	public void set_AutoApplyPoliceReinforcementInvite(bool value) { }

	[CompilerGenerated]
	public void set_FriendRequests(PermittedSocialGroups value) { }

	[CompilerGenerated]
	public void set_InvitationsToTheClan(PermittedSocialGroups value) { }

	[CompilerGenerated]
	public void set_InvitationsToTheGroup(PermittedSocialGroups value) { }

}

