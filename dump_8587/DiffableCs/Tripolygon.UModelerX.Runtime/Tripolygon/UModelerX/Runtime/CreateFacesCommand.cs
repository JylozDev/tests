namespace Tripolygon.UModelerX.Runtime;

public class CreateFacesCommand : UMXModelerCommandBase
{
	private class CmdFace
	{
		[SerializeField]
		public int newFaceID; //Field offset: 0x10
		[SerializeField]
		public List<Int32> newLoopIDs; //Field offset: 0x18
		[SerializeField]
		public List<Int32> newEdgeIDs; //Field offset: 0x20
		[SerializeField]
		public Int32[] faceAllEdgeIDs; //Field offset: 0x28

		public CmdFace() { }

	}

	public struct CmdRawFace
	{
		public Int32[] vertexIDs; //Field offset: 0x0

	}

	[SerializeField]
	private CmdFace[] newFaces; //Field offset: 0x58
	[SerializeField]
	private CmdRawFace[] rawFaces; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <NewFaceIDs>k__BackingField; //Field offset: 0x68

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public private Int32[] NewFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal CmdRawFace[] RawFaces
	{
		internal get { } //Length: 5
	}

	public CreateFacesCommand() { }

	public CreateFacesCommand(List<List`1<Int32>> inVertexIDsArray) { }

	public CreateFacesCommand(List<Int32>[] inVertexIDsArray) { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_NewFaceIDs() { }

	internal CmdRawFace[] get_RawFaces() { }

	protected virtual EdMesh GetEdMesh() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_NewFaceIDs(Int32[] value) { }

}

