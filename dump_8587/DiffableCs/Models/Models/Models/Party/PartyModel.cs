namespace Models.Models.Party;

public class PartyModel
{
	private readonly HashSet<Int32> _entities; //Field offset: 0x10
	private readonly HashSet<Int64> _memberPublicIds; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BattlePartyData <Data>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly LocationEnterGroupDescription <EnterGroup>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly HashSet<Int32> <Entities>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly HashSet<Int64> <MemberPublicIds>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PartyVehiclesModel <Vehicles>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <WantedPoints>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly BattleReadyCheckModel <BecomeRobberReadyCheckModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly RobberAuthorityModel <RobberAuthority>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly BattleReadyCheckModel <CopRecruitingReadyCheckModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly long <ShooterTeammatesJoinEndTs>k__BackingField; //Field offset: 0x70

	public BattleReadyCheckModel BecomeRobberReadyCheckModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleReadyCheckModel CopRecruitingReadyCheckModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePartyData Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationEnterGroupDescription EnterGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Int32> Entities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Int64> MemberPublicIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MembersCount
	{
		 get { } //Length: 60
	}

	public RobberAuthorityModel RobberAuthority
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ShooterTeammatesJoinEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyVehiclesModel Vehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> WantedPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyModel(string id, IReadOnlyCollection<Int64> memberPublicIds, BattlePartyData data, long now, LocationEnterGroupDescription enterGroup) { }

	public void Add(int entityId) { }

	public bool Contains(int entityId) { }

	[CompilerGenerated]
	public BattleReadyCheckModel get_BecomeRobberReadyCheckModel() { }

	[CompilerGenerated]
	public BattleReadyCheckModel get_CopRecruitingReadyCheckModel() { }

	[CompilerGenerated]
	public BattlePartyData get_Data() { }

	[CompilerGenerated]
	public LocationEnterGroupDescription get_EnterGroup() { }

	[CompilerGenerated]
	public HashSet<Int32> get_Entities() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public HashSet<Int64> get_MemberPublicIds() { }

	public int get_MembersCount() { }

	[CompilerGenerated]
	public RobberAuthorityModel get_RobberAuthority() { }

	[CompilerGenerated]
	public long get_ShooterTeammatesJoinEndTs() { }

	[CompilerGenerated]
	public PartyVehiclesModel get_Vehicles() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_WantedPoints() { }

	public void Remove(int entityId) { }

	public void UpdateMemberPublicIds(IReadOnlyCollection<Int64> memberPublicIds) { }

}

