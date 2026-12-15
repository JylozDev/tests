namespace Tripolygon.UModelerX.Runtime;

public class UVPeltCommand : UVPositionCommand, IUMXCommandUndoLabel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Int32, <>f__AnonymousType11`2<Int32, Int32>> <>9__6_0; //Field offset: 0x8
		public static Func<<>f__AnonymousType11`2<Int32, Int32>, Int32> <>9__6_1; //Field offset: 0x10
		public static Func<<>f__AnonymousType11`2<Int32, Int32>, Int32> <>9__6_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal <>f__AnonymousType11<Int32, Int32> <Backup>b__6_0(int x, int i) { }

		internal int <Backup>b__6_1(<>f__AnonymousType11<Int32, Int32> e) { }

		internal int <Backup>b__6_2(<>f__AnonymousType11<Int32, Int32> e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public UVPeltCommand <>4__this; //Field offset: 0x10
		public Properties properties; //Field offset: 0x18
		public object lockObj; //Field offset: 0x30
		public HashSet<Int32> loopIDs; //Field offset: 0x38

		public <>c__DisplayClass11_0() { }

		internal void <Assign>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public UVPeltCommand <>4__this; //Field offset: 0x10
		public object lockObj; //Field offset: 0x18
		public HashSet<Int32> loopIDs; //Field offset: 0x20

		public <>c__DisplayClass5_0() { }

		internal void <OnExecute>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	private ConcurrentDictionary<Int32, HashSet`1<Int32>> islandGroup; //Field offset: 0x78
	private Dictionary<Int32, Int32> uvID2Index; //Field offset: 0x80
	[SerializeField]
	private Vector2[] PeltUVs; //Field offset: 0x88
	private UVPeltUnwrapper[] UVPeltUnwrappers; //Field offset: 0x90
	private Properties properties; //Field offset: 0x98

	private override string Tripolygon.UModelerX.Runtime.IUMXCommandUndoLabel.UndoRedoLabel
	{
		private get { } //Length: 44
	}

	public UVPeltCommand(Properties properties, int uvChannel) { }

	[CompilerGenerated]
	private Vector2 <Backup>b__6_3(int x) { }

	public void Assign(Properties properties) { }

	private void Backup() { }

	private void Init() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	private override string Tripolygon.UModelerX.Runtime.IUMXCommandUndoLabel.get_UndoRedoLabel() { }

}

