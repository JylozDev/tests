namespace Models.Data;

public class ClanBattleTeamData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanBattleMemberSlotDescription, ClanBattleMemberData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ClanBattleMemberData <.ctor>b__0_0(ClanBattleMemberSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEmblemDescription> <ClanEmblem>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleMemberData> <ClanMembersData>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<ClanEmblemDescription> ClanEmblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleMemberData> ClanMembersData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleTeamData() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEmblemDescription> get_ClanEmblem() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanId() { }

	[CompilerGenerated]
	public ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleMemberData> get_ClanMembersData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanName() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

}

