namespace Models.References.HoldingCell;

[BinarySerializable]
public class HoldingCellDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly OrientedPoint[] <SpawnPointsInside>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly OrientedPoint[] <SpawnPointsOutside>k__BackingField; //Field offset: 0x28

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public OrientedPoint[] SpawnPointsInside
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OrientedPoint[] SpawnPointsOutside
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HoldingCellDescription(Vector3 position, OrientedPoint[] spawnPointsInside, OrientedPoint[] spawnPointsOutside) { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public OrientedPoint[] get_SpawnPointsInside() { }

	[CompilerGenerated]
	public OrientedPoint[] get_SpawnPointsOutside() { }

}

