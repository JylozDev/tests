namespace Models.References.ClanBattle;

[BinarySerializable]
public class LocationClanBattleConquestObjectDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		public ClanConquestObjectTypeDescription clanConquestObjectType; //Field offset: 0x10

		public <>c__DisplayClass36_0() { }

		internal ClanConquestObjectTypeDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<ClanConquestObjectTypeDescription> <ClanConquestObjectTypeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <FlagPosition>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly OBB <FlagObb>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly LocationClanBattleTeamZoneDescription <DefendTeamZone>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly LocationClanBattleTeamZoneDescription <AttackTeamZone>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly AABB <FlagAabb>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreStaticBodies>k__BackingField; //Field offset: 0xC0

	public LocationClanBattleTeamZoneDescription AttackTeamZone
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanConquestObjectTypeDescription ClanConquestObjectType
	{
		 get { } //Length: 37
	}

	public Func<ClanConquestObjectTypeDescription> ClanConquestObjectTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationClanBattleTeamZoneDescription DefendTeamZone
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public AABB FlagAabb
	{
		[CompilerGenerated]
		 get { } //Length: 27
	}

	public OBB FlagObb
	{
		[CompilerGenerated]
		 get { } //Length: 51
	}

	public Vector3 FlagPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationClanBattleConquestObjectDescription(Func<ClanConquestObjectTypeDescription> clanConquestObjectTypeFunc, Vector3 flagPosition, OBB flagObb, LocationClanBattleTeamZoneDescription defendTeamZone, LocationClanBattleTeamZoneDescription attackTeamZone, Vector3 position, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

	[CompilerGenerated]
	public LocationClanBattleTeamZoneDescription get_AttackTeamZone() { }

	public ClanConquestObjectTypeDescription get_ClanConquestObjectType() { }

	[CompilerGenerated]
	public Func<ClanConquestObjectTypeDescription> get_ClanConquestObjectTypeFunc() { }

	[CompilerGenerated]
	public LocationClanBattleTeamZoneDescription get_DefendTeamZone() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public AABB get_FlagAabb() { }

	[CompilerGenerated]
	public OBB get_FlagObb() { }

	[CompilerGenerated]
	public Vector3 get_FlagPosition() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreStaticBodies() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public static LocationClanBattleConquestObjectDescription New(ClanConquestObjectTypeDescription clanConquestObjectType, Vector3 flagPosition, OBB flagObb, LocationClanBattleTeamZoneDescription defendTeamZone, LocationClanBattleTeamZoneDescription attackTeamZone, Vector3 position, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies) { }

}

