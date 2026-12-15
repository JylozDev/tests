namespace Tripolygon.UModelerX.Runtime;

public class UVAlignmentFollowQuadCommand : UVPositionCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private int <AnchorFaceID>k__BackingField; //Field offset: 0x80

	public int AnchorFaceID
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private UVAlignmentFollowQuadCommand() { }

	public UVAlignmentFollowQuadCommand(UModelerXEditableMesh modelerMesh, int inAnchorFaceID, IEnumerable<Int32> inFaceIDs = null) { }

	[CompilerGenerated]
	public int get_AnchorFaceID() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_AnchorFaceID(int value) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

}

