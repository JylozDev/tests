namespace Game.Global;

public class SwitchRealmFriendsTooltipModel
{
	[CompilerGenerated]
	private SteamFriend <Friend>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<SteamFriend> <Friends>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Vector2 <TargetTopLeftCorner>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Vector2 <TargetSize>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Version>k__BackingField; //Field offset: 0x30

	public private SteamFriend Friend
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<SteamFriend> Friends
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsOpened
	{
		 get { } //Length: 19
	}

	public private Vector2 TargetSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 TargetTopLeftCorner
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private int Version
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SwitchRealmFriendsTooltipModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public SteamFriend get_Friend() { }

	[CompilerGenerated]
	public List<SteamFriend> get_Friends() { }

	public bool get_IsOpened() { }

	[CompilerGenerated]
	public Vector2 get_TargetSize() { }

	[CompilerGenerated]
	public Vector2 get_TargetTopLeftCorner() { }

	[CompilerGenerated]
	public int get_Version() { }

	public void OpenFriend(SteamFriend friend, Vector2 targetTopLeftCorner, Vector2 targetSize) { }

	public void OpenFriends(List<SteamFriend> friends, Vector2 targetTopLeftCorner, Vector2 targetSize) { }

	private void Set(SteamFriend friend, List<SteamFriend> friends, Vector2 targetTopLeftCorner, Vector2 targetSize) { }

	[CompilerGenerated]
	private void set_Friend(SteamFriend value) { }

	[CompilerGenerated]
	private void set_Friends(List<SteamFriend> value) { }

	[CompilerGenerated]
	private void set_TargetSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_TargetTopLeftCorner(Vector2 value) { }

	[CompilerGenerated]
	private void set_Version(int value) { }

}

