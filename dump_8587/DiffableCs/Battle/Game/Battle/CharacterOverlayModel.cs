namespace Game.Battle;

public class CharacterOverlayModel
{
	private readonly BattleCharacterSlotModel _slotModel; //Field offset: 0x10
	[CompilerGenerated]
	private UserColorType <UserType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CharacterStatus <Status>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private long <StatusEndTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <StatusDuration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <BribeAmount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <InScreen>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Vector2 <AnchoredPosition>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private VisibleState <VisibleState>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private bool <IsVisible>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsNicknameVisible>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private bool <IsIndicatorVisible>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	private bool <IsVoiceIndicatorVisible>k__BackingField; //Field offset: 0x53
	[CompilerGenerated]
	private bool <IsStatusVisible>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private float <NicknameContainerAlpha>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsInNicknameDistance>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private bool <IsInClanMemberIndicatorDistance>k__BackingField; //Field offset: 0x5D

	public Vector2 AnchoredPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public int BribeAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string ClanTag
	{
		 get { } //Length: 29
	}

	public bool InScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsInClanMemberIndicatorDistance
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsIndicatorVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsInNicknameDistance
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsNicknameVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsStatusVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsVoiceIndicatorVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float NicknameContainerAlpha
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public long PublicId
	{
		 get { } //Length: 29
	}

	public CharacterStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long StatusDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long StatusEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public UserColorType UserType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public VisibleState VisibleState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public CharacterOverlayModel(BattleCharacterSlotModel slotModel) { }

	[CompilerGenerated]
	public Vector2 get_AnchoredPosition() { }

	[CompilerGenerated]
	public int get_BribeAmount() { }

	public string get_ClanTag() { }

	[CompilerGenerated]
	public bool get_InScreen() { }

	[CompilerGenerated]
	public bool get_IsInClanMemberIndicatorDistance() { }

	[CompilerGenerated]
	public bool get_IsIndicatorVisible() { }

	[CompilerGenerated]
	public bool get_IsInNicknameDistance() { }

	[CompilerGenerated]
	public bool get_IsNicknameVisible() { }

	[CompilerGenerated]
	public bool get_IsStatusVisible() { }

	[CompilerGenerated]
	public bool get_IsVisible() { }

	[CompilerGenerated]
	public bool get_IsVoiceIndicatorVisible() { }

	[CompilerGenerated]
	public float get_NicknameContainerAlpha() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public long get_PublicId() { }

	[CompilerGenerated]
	public CharacterStatus get_Status() { }

	[CompilerGenerated]
	public long get_StatusDuration() { }

	[CompilerGenerated]
	public long get_StatusEndTs() { }

	[CompilerGenerated]
	public UserColorType get_UserType() { }

	[CompilerGenerated]
	public VisibleState get_VisibleState() { }

	[CompilerGenerated]
	public void set_AnchoredPosition(Vector2 value) { }

	[CompilerGenerated]
	public void set_BribeAmount(int value) { }

	[CompilerGenerated]
	public void set_InScreen(bool value) { }

	[CompilerGenerated]
	public void set_IsInClanMemberIndicatorDistance(bool value) { }

	[CompilerGenerated]
	public void set_IsIndicatorVisible(bool value) { }

	[CompilerGenerated]
	public void set_IsInNicknameDistance(bool value) { }

	[CompilerGenerated]
	public void set_IsNicknameVisible(bool value) { }

	[CompilerGenerated]
	public void set_IsStatusVisible(bool value) { }

	[CompilerGenerated]
	public void set_IsVisible(bool value) { }

	[CompilerGenerated]
	public void set_IsVoiceIndicatorVisible(bool value) { }

	[CompilerGenerated]
	public void set_NicknameContainerAlpha(float value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public void set_Status(CharacterStatus value) { }

	[CompilerGenerated]
	public void set_StatusDuration(long value) { }

	[CompilerGenerated]
	public void set_StatusEndTs(long value) { }

	[CompilerGenerated]
	public void set_UserType(UserColorType value) { }

	[CompilerGenerated]
	public void set_VisibleState(VisibleState value) { }

}

