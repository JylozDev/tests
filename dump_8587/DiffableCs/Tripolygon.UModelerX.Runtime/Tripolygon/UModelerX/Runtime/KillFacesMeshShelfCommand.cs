namespace Tripolygon.UModelerX.Runtime;

public class KillFacesMeshShelfCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x68

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public KillFacesMeshShelfCommand() { }

	public KillFacesMeshShelfCommand(IEnumerable<Int32> inFaceIDs) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

