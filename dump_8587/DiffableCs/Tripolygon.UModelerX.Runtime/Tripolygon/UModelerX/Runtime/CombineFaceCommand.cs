namespace Tripolygon.UModelerX.Runtime;

public class CombineFaceCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public HashSet<Int32> innerEdges; //Field offset: 0x10
		public CombineFaceCommand <>4__this; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal bool <ExecuteCommandsImpl>b__0(int loopID) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FaceIDList>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <createdFaceIDList>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Dictionary<Int32, Int32> <combineLists>k__BackingField; //Field offset: 0x70

	public private Dictionary<Int32, Int32> combineLists
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<Int32> createdFaceIDList
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public List<Int32> FaceIDList
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CombineFaceCommand() { }

	public CombineFaceCommand(List<Int32> inFaceIDList) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Dictionary<Int32, Int32> get_combineLists() { }

	[CompilerGenerated]
	public List<Int32> get_createdFaceIDList() { }

	[CompilerGenerated]
	public List<Int32> get_FaceIDList() { }

	private List<List`1<Int32>> GetCombineFaceLists() { }

	[CompilerGenerated]
	private void set_combineLists(Dictionary<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_createdFaceIDList(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FaceIDList(List<Int32> value) { }

}

