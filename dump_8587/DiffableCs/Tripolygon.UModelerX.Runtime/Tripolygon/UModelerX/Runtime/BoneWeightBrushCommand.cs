namespace Tripolygon.UModelerX.Runtime;

public class BoneWeightBrushCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	internal enum WeightBrushType : int
	{
		Mix = 0,
		Add = 1,
		Subtract = 2,
		Blur = 3,
		Lighten = 4,
		Darken = 5,
	}

	[CompilerGenerated]
	private List<Int32> <VertexIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private List<Single> <VertexWeights>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private int <SelectedBoneIndex>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private bool <RemoveBone>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private WeightBrushType <BrushType>k__BackingField; //Field offset: 0x80
	public Dictionary<Int32, Single> startValue; //Field offset: 0x88
	public Dictionary<Int32, Single> endValue; //Field offset: 0x90

	public WeightBrushType BrushType
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool RemoveBone
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int SelectedBoneIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public List<Int32> VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Single> VertexWeights
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public BoneWeightBrushCommand(Dictionary<Int32, Single> inNewVertices, int inSelectedBoneIndex) { }

	public BoneWeightBrushCommand(WeightBrushType inBrushType, int inSelectedBoneIndex) { }

	public void Assign(Dictionary<Int32, Single> newVertices, float inWeight, int inSelectedBoneIndex) { }

	[CompilerGenerated]
	public WeightBrushType get_BrushType() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_RemoveBone() { }

	[CompilerGenerated]
	public int get_SelectedBoneIndex() { }

	[CompilerGenerated]
	public List<Int32> get_VertexIDs() { }

	[CompilerGenerated]
	public List<Single> get_VertexWeights() { }

	[CompilerGenerated]
	public void set_BrushType(WeightBrushType value) { }

	[CompilerGenerated]
	public void set_RemoveBone(bool value) { }

	[CompilerGenerated]
	public void set_SelectedBoneIndex(int value) { }

	[CompilerGenerated]
	public void set_VertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_VertexWeights(List<Single> value) { }

	public void StartModify(int vertexID) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

	private void UpdateBoneWeight() { }

}

