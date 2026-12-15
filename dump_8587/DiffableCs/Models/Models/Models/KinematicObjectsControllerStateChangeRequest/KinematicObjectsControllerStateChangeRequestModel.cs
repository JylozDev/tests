namespace Models.Models.KinematicObjectsControllerStateChangeRequest;

public class KinematicObjectsControllerStateChangeRequestModel
{
	[CompilerGenerated]
	private long <RequestTs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsIgnoreCooldown>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsTriggeredByCharacter>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private int <CharacterEntityId>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private PlayerRoleDescription <CharacterRole>k__BackingField; //Field offset: 0x20

	public private int CharacterEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PlayerRoleDescription CharacterRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsIgnoreCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsRequested
	{
		 get { } //Length: 9
	}

	public private bool IsTriggeredByCharacter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private long RequestTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public KinematicObjectsControllerStateChangeRequestModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public int get_CharacterEntityId() { }

	[CompilerGenerated]
	public PlayerRoleDescription get_CharacterRole() { }

	[CompilerGenerated]
	public bool get_IsIgnoreCooldown() { }

	public bool get_IsRequested() { }

	[CompilerGenerated]
	public bool get_IsTriggeredByCharacter() { }

	[CompilerGenerated]
	public long get_RequestTs() { }

	public void Request(long ts) { }

	public void Request(long ts, bool ignoreCooldown, bool isTriggeredByCharacter, int characterEntityId, PlayerRoleDescription characterRole) { }

	private void Set(long ts, bool ignoreCooldown, bool isTriggeredByCharacter, int characterEntityId, PlayerRoleDescription characterRole) { }

	[CompilerGenerated]
	private void set_CharacterEntityId(int value) { }

	[CompilerGenerated]
	private void set_CharacterRole(PlayerRoleDescription value) { }

	[CompilerGenerated]
	private void set_IsIgnoreCooldown(bool value) { }

	[CompilerGenerated]
	private void set_IsTriggeredByCharacter(bool value) { }

	[CompilerGenerated]
	private void set_RequestTs(long value) { }

}

