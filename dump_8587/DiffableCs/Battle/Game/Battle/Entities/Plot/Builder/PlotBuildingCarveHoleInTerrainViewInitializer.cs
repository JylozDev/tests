namespace Game.Battle.Entities.Plot.Builder;

public static class PlotBuildingCarveHoleInTerrainViewInitializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IReadOnlyList`1<TerrainCarveZoneDescription>, Int32> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Initialize>b__0_0(IReadOnlyList<TerrainCarveZoneDescription> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public MeshContainer container; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal void <Initialize>b__1() { }

		internal void <Initialize>b__2() { }

	}

	[CompilerGenerated]
	private struct <CutoutAndSimplify>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MeshTransformationTool meshTool; //Field offset: 0x28
		public Mesh originalMesh; //Field offset: 0x30
		public Obb[] obbs; //Field offset: 0x38
		public MeshContainer container; //Field offset: 0x40
		public IDisposable dMesh; //Field offset: 0x48
		public LocationPlotSpotView plotSpotView; //Field offset: 0x50
		public IDisposable dLodMesh; //Field offset: 0x58
		private TaskAwaiter<MeshResult> <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class MeshContainer
	{
		public Mesh GeneratedMesh; //Field offset: 0x10
		public Mesh GeneratedLodMesh; //Field offset: 0x18
		public CancellationTokenSource Cancellation; //Field offset: 0x20

		public MeshContainer() { }

	}


	[AsyncStateMachine(typeof(<CutoutAndSimplify>d__1))]
	private static void CutoutAndSimplify(Mesh originalMesh, Obb[] obbs, LocationPlotSpotView plotSpotView, MeshTransformationTool meshTool, MeshContainer container, IDisposable dMesh, IDisposable dLodMesh) { }

	public static void Initialize(BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, PlotSlotDescription description, Dictionary<PlotConstructionSlotDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> terrainCarveZones, out LocationPlotSpotView dirtySpotView, IDisposable dMesh, IDisposable dLodMesh, IRegisterDisposable rdMesh, IRegisterDisposable rdLodMesh, IRegisterDisposable registerDisposable) { }

}

