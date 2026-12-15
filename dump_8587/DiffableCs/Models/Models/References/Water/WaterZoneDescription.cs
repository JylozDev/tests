namespace Models.References.Water;

[BinarySerializable]
public class WaterZoneDescription
{
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <SurfacePlaneDistance>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsDecorative>k__BackingField; //Field offset: 0x1C

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsDecorative
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SurfacePlaneDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public WaterZoneDescription(CollidersDescription colliders, float surfacePlaneDistance, bool isDecorative) { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public bool get_IsDecorative() { }

	[CompilerGenerated]
	public float get_SurfacePlaneDistance() { }

}

