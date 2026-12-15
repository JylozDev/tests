namespace Tripolygon.UModelerX.Runtime;

public class CreateFaceCommand : UMXModelerCommandBase
{
	internal class UVChannelData
	{
		public int Channel; //Field offset: 0x10
		public Int32[] UVIDs; //Field offset: 0x18

		public UVChannelData() { }

	}

	[SerializeField]
	private int newFaceID; //Field offset: 0x58
	[SerializeField]
	private bool isNGon; //Field offset: 0x5C
	[SerializeField]
	private List<Int32> newLoopIDs; //Field offset: 0x60
	[SerializeField]
	private List<Int32> newEdgeIDs; //Field offset: 0x68
	[SerializeField]
	private List<Int32> reviveEdgeIDs; //Field offset: 0x70
	[SerializeField]
	private Int32[] faceAllEdgeIDs; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UVIDs>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private List<UVChannelData> <AdditionalChannelUVIDs>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private int <ReservedFaceID>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <ReservedEdgeIDs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private PlaneEx <HintPlane>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private bool <ContainsHintPlane>k__BackingField; //Field offset: 0x154
	[CompilerGenerated]
	[SerializeField]
	private int <NewFaceID>k__BackingField; //Field offset: 0x158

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

	public bool ContainsHintPlane
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public PlaneEx HintPlane
	{
		[CompilerGenerated]
		 get { } //Length: 127
		[CompilerGenerated]
		 set { } //Length: 124
	}

	public private int NewFaceID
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
		 set { } //Length: 19
	}

	public int ReservedFaceID
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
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
		 set { } //Length: 16
	}

	public CreateFaceCommand(List<Int32> inVertexIDs, List<Int32> inUVIDs) { }

	public CreateFaceCommand() { }

	public CreateFaceCommand(List<Int32> inVertexIDs, int inReservedFaceID, List<Int32> inReservedEdgeIDs) { }

	public CreateFaceCommand(List<Int32> inVertexIDs) { }

	public CreateFaceCommand(List<Int32> inVertexIDs, int inReservedFaceID, List<Int32> inReservedEdgeIDs, PlaneEx inHintPlane) { }

	public virtual void BackupData() { }

	[CompilerGenerated]
	public List<UVChannelData> get_AdditionalChannelUVIDs() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_ContainsHintPlane() { }

	[CompilerGenerated]
	public PlaneEx get_HintPlane() { }

	[CompilerGenerated]
	public int get_NewFaceID() { }

	[CompilerGenerated]
	public Int32[] get_ReservedEdgeIDs() { }

	[CompilerGenerated]
	public int get_ReservedFaceID() { }

	[CompilerGenerated]
	public Int32[] get_UVIDs() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_AdditionalChannelUVIDs(List<UVChannelData> value) { }

	[CompilerGenerated]
	public void set_ContainsHintPlane(bool value) { }

	[CompilerGenerated]
	public void set_HintPlane(PlaneEx value) { }

	[CompilerGenerated]
	private void set_NewFaceID(int value) { }

	[CompilerGenerated]
	public void set_ReservedEdgeIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_ReservedFaceID(int value) { }

	[CompilerGenerated]
	public void set_UVIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

	public void SetNGon() { }

}

