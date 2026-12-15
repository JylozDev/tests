namespace Tripolygon.UModelerX.Runtime;

public class CreateFaceHoleCommand : UMXModelerCommandBase
{
	internal class UVChannelData
	{
		public int Channel; //Field offset: 0x10
		public Int32[] UVIDs; //Field offset: 0x18

		public UVChannelData() { }

	}

	[SerializeField]
	private int newFaceHoleID; //Field offset: 0x58
	[SerializeField]
	private List<Int32> newLoopIDs; //Field offset: 0x60
	[SerializeField]
	private List<Int32> newEdgeIDs; //Field offset: 0x68
	[SerializeField]
	private Int32[] faceAllEdgeIDs; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private int <FaceID>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private int <ReservedFaceHoleID>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <ReservedEdgeIDs>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UVIDs>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private List<UVChannelData> <AdditionalChannelUVIDs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private int <NewFaceHoleID>k__BackingField; //Field offset: 0xA0

	public List<UVChannelData> AdditionalChannelUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public int FaceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private int NewFaceHoleID
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public Int32[] ReservedEdgeIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public int ReservedFaceHoleID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Int32[] UVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public CreateFaceHoleCommand(int inFaceID, List<Int32> inVertexIDs, int inReservedFaceHoleID, List<Int32> inReservedEdgeIDs) { }

	public CreateFaceHoleCommand(int inFaceID, List<Int32> inVertexIDs) { }

	public CreateFaceHoleCommand() { }

	public virtual void BackupData() { }

	[CompilerGenerated]
	public List<UVChannelData> get_AdditionalChannelUVIDs() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public int get_FaceID() { }

	[CompilerGenerated]
	public int get_NewFaceHoleID() { }

	[CompilerGenerated]
	public Int32[] get_ReservedEdgeIDs() { }

	[CompilerGenerated]
	public int get_ReservedFaceHoleID() { }

	[CompilerGenerated]
	public Int32[] get_UVIDs() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_AdditionalChannelUVIDs(List<UVChannelData> value) { }

	[CompilerGenerated]
	public void set_FaceID(int value) { }

	[CompilerGenerated]
	private void set_NewFaceHoleID(int value) { }

	[CompilerGenerated]
	public void set_ReservedEdgeIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_ReservedFaceHoleID(int value) { }

	[CompilerGenerated]
	public void set_UVIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

}

