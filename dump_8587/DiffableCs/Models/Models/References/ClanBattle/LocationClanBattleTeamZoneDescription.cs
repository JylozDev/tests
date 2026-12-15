namespace Models.References.ClanBattle;

[BinarySerializable]
public class LocationClanBattleTeamZoneDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BoxColliderDescription[] <BlockingBoxColliders>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly OBB <Obb>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly LocationEnterPoint[] <SpawnPoints>k__BackingField; //Field offset: 0x78

	public BoxColliderDescription[] BlockingBoxColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OBB Obb
	{
		[CompilerGenerated]
		 get { } //Length: 51
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationEnterPoint[] SpawnPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationClanBattleTeamZoneDescription(Vector3 position, OBB obb, BoxColliderDescription[] blockingBoxColliders, LocationEnterPoint[] spawnPoints) { }

	[CompilerGenerated]
	public BoxColliderDescription[] get_BlockingBoxColliders() { }

	[CompilerGenerated]
	public OBB get_Obb() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public LocationEnterPoint[] get_SpawnPoints() { }

}

