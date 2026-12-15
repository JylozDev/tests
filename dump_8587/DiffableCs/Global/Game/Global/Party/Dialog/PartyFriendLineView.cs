namespace Game.Global.Party.Dialog;

public class PartyFriendLineView : MonoBehaviour
{
	[SerializeField]
	private TMP_Text _nickname; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private FriendAvatarView <FriendAvatarView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <InviteButtonView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LoadingView <InviteLoadingView>k__BackingField; //Field offset: 0x38

	public private FriendAvatarView FriendAvatarView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView InviteButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadingView InviteLoadingView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PartyFriendLineView() { }

	[CompilerGenerated]
	public FriendAvatarView get_FriendAvatarView() { }

	[CompilerGenerated]
	public CompositeButtonView get_InviteButtonView() { }

	[CompilerGenerated]
	public LoadingView get_InviteLoadingView() { }

	[CompilerGenerated]
	private void set_FriendAvatarView(FriendAvatarView value) { }

	[CompilerGenerated]
	private void set_InviteButtonView(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_InviteLoadingView(LoadingView value) { }

	public void SetNickname(string nickname) { }

}

