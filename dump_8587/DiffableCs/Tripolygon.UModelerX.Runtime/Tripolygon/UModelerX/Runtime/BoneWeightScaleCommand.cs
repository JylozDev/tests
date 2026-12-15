namespace Tripolygon.UModelerX.Runtime;

public class BoneWeightScaleCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <VertexIDs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <BoneIndex>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private float <BoneScale>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[SerializeField]
	private bool <RemoveBone>k__BackingField; //Field offset: 0x68

	public int BoneIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float BoneScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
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

	public List<Int32> VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public BoneWeightScaleCommand() { }

	public BoneWeightScaleCommand(IEnumerable<Int32> inVertexIDs, int inBoneIndex, float inBoneScale) { }

	public virtual void BackupData() { }

	[CompilerGenerated]
	public int get_BoneIndex() { }

	[CompilerGenerated]
	public float get_BoneScale() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_RemoveBone() { }

	[CompilerGenerated]
	public List<Int32> get_VertexIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_BoneIndex(int value) { }

	[CompilerGenerated]
	public void set_BoneScale(float value) { }

	[CompilerGenerated]
	public void set_RemoveBone(bool value) { }

	[CompilerGenerated]
	public void set_VertexIDs(List<Int32> value) { }

}

