namespace Models.References.RandomStaticGeometry;

[BinarySerializable]
public class RandomStaticGeometryGroupItemDescription
{
	[CompilerGenerated]
	private readonly int <Weight>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x18

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Weight
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public RandomStaticGeometryGroupItemDescription(int weight, CollidersDescription colliders) { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	[CompilerGenerated]
	public int get_Weight() { }

}

