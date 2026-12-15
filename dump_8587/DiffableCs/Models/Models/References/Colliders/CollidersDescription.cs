namespace Models.References.Colliders;

[BinarySerializable]
public class CollidersDescription
{
	[CompilerGenerated]
	private readonly BoxColliderDescription[] <Boxes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TriangleColliderDescription[] <Triangles>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CapsuleColliderDescription[] <Capsules>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HullColliderDescription[] <Hulls>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HullShapeData[] <HullData>k__BackingField; //Field offset: 0x30

	public BoxColliderDescription[] Boxes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlySpan<BoxColliderDescription> BoxesSpan
	{
		 get { } //Length: 108
	}

	public CapsuleColliderDescription[] Capsules
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlySpan<CapsuleColliderDescription> CapsulesSpan
	{
		 get { } //Length: 108
	}

	public HullShapeData[] HullData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlySpan<HullShapeData> HullDataSpan
	{
		 get { } //Length: 108
	}

	public HullColliderDescription[] Hulls
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlySpan<HullColliderDescription> HullsSpan
	{
		 get { } //Length: 108
	}

	public TriangleColliderDescription[] Triangles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlySpan<TriangleColliderDescription> TrianglesSpan
	{
		 get { } //Length: 108
	}

	public CollidersDescription(BoxColliderDescription[] boxes, TriangleColliderDescription[] triangles, CapsuleColliderDescription[] capsules, HullColliderDescription[] hulls, HullShapeData[] hullData) { }

	[CompilerGenerated]
	public BoxColliderDescription[] get_Boxes() { }

	public ReadOnlySpan<BoxColliderDescription> get_BoxesSpan() { }

	[CompilerGenerated]
	public CapsuleColliderDescription[] get_Capsules() { }

	public ReadOnlySpan<CapsuleColliderDescription> get_CapsulesSpan() { }

	[CompilerGenerated]
	public HullShapeData[] get_HullData() { }

	public ReadOnlySpan<HullShapeData> get_HullDataSpan() { }

	[CompilerGenerated]
	public HullColliderDescription[] get_Hulls() { }

	public ReadOnlySpan<HullColliderDescription> get_HullsSpan() { }

	[CompilerGenerated]
	public TriangleColliderDescription[] get_Triangles() { }

	public ReadOnlySpan<TriangleColliderDescription> get_TrianglesSpan() { }

}

