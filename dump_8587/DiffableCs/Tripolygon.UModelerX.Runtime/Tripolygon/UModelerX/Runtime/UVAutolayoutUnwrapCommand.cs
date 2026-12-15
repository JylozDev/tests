namespace Tripolygon.UModelerX.Runtime;

public class UVAutolayoutUnwrapCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <HistoryFaceIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private int <MaterialIndex>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private int <UVChannel>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <PlacedFaceIDs>k__BackingField; //Field offset: 0x78

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Int32[] HistoryFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int MaterialIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Int32[] PlacedFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int UVChannel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public UVAutolayoutUnwrapCommand() { }

	public UVAutolayoutUnwrapCommand(UModelerXEditableMesh inModelerMesh, List<Int32> inFaceIDs, List<Int32> inHistoryFaceIDs, int inMaterialIndex) { }

	[CompilerGenerated]
	private bool <ExecuteCommandsImpl>b__0_0(int a) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_HistoryFaceIDs() { }

	[CompilerGenerated]
	public int get_MaterialIndex() { }

	[CompilerGenerated]
	public Int32[] get_PlacedFaceIDs() { }

	[CompilerGenerated]
	public int get_UVChannel() { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_HistoryFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_MaterialIndex(int value) { }

	[CompilerGenerated]
	public void set_PlacedFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_UVChannel(int value) { }

}

