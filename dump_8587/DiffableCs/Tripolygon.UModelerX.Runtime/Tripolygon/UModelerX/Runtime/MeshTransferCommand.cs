namespace Tripolygon.UModelerX.Runtime;

public abstract class MeshTransferCommand : UMXModelerCommandBase
{
	internal enum TransferData : int
	{
		Normal = 0,
	}

	internal enum TransferOption : int
	{
		NearestFaceCorner = 0,
	}

	[CompilerGenerated]
	[SerializeField]
	private Mesh <Mesh>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Matrix4x4 <LocalToWorldMatrix>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <IsRaycast>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private float <Range>k__BackingField; //Field offset: 0xA4

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool IsRaycast
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Matrix4x4 LocalToWorldMatrix
	{
		[CompilerGenerated]
		 get { } //Length: 41
		[CompilerGenerated]
		 set { } //Length: 38
	}

	public abstract EdBuildHint MarkHint
	{
		 get { } //Length: 0
	}

	public Mesh Mesh
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public float Range
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	protected abstract TransferLoop transferLoop
	{
		 get { } //Length: 0
	}

	protected MeshTransferCommand() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_IsRaycast() { }

	[CompilerGenerated]
	public Matrix4x4 get_LocalToWorldMatrix() { }

	public abstract EdBuildHint get_MarkHint() { }

	[CompilerGenerated]
	public Mesh get_Mesh() { }

	[CompilerGenerated]
	public float get_Range() { }

	protected abstract TransferLoop get_transferLoop() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_IsRaycast(bool value) { }

	[CompilerGenerated]
	public void set_LocalToWorldMatrix(Matrix4x4 value) { }

	[CompilerGenerated]
	public void set_Mesh(Mesh value) { }

	[CompilerGenerated]
	public void set_Range(float value) { }

}

