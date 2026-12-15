namespace Models.Models.RoleTime;

public class RoleTimeModel
{
	[CompilerGenerated]
	private long <StartTs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private PlayerRoleDescription <Role>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <PartySize>k__BackingField; //Field offset: 0x20

	public private int PartySize
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PlayerRoleDescription Role
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public RoleTimeModel() { }

	[CompilerGenerated]
	public int get_PartySize() { }

	[CompilerGenerated]
	public PlayerRoleDescription get_Role() { }

	[CompilerGenerated]
	public long get_StartTs() { }

	public void Set(long startTs, PlayerRoleDescription role, int partySize) { }

	[CompilerGenerated]
	private void set_PartySize(int value) { }

	[CompilerGenerated]
	private void set_Role(PlayerRoleDescription value) { }

	[CompilerGenerated]
	private void set_StartTs(long value) { }

}

