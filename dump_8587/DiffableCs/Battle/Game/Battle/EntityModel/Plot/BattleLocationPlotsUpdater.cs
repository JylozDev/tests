namespace Game.Battle.EntityModel.Plot;

public class BattleLocationPlotsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPrimitiveModel`1<MainBuildingDescription>, MainBuildingDescription> <>9__3_0; //Field offset: 0x8
		public static Func<MainBuildingDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> <>9__3_1; //Field offset: 0x10
		public static Func<PlotOutbuildingSlotModel, OutbuildingDescription> <>9__3_3; //Field offset: 0x18
		public static Func<OutbuildingDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> <>9__3_4; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal MainBuildingDescription <.ctor>b__3_0(IPrimitiveModel<MainBuildingDescription> model) { }

		internal IReadOnlyList<TerrainCarveZoneDescription> <.ctor>b__3_1(MainBuildingDescription description) { }

		internal OutbuildingDescription <.ctor>b__3_3(PlotOutbuildingSlotModel model) { }

		internal IReadOnlyList<TerrainCarveZoneDescription> <.ctor>b__3_4(OutbuildingDescription description) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public BattleModel battleModel; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		public PlotSlotModel plotSlotModel; //Field offset: 0x10
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass3_1() { }

		internal bool <.ctor>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_2
	{
		public OutbuildingSlotDescription outbuildingSlotDescription; //Field offset: 0x10
		public <>c__DisplayClass3_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass3_2() { }

		internal bool <.ctor>b__5() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly LocationBuilderModelPlotsUpdater _locationBuilderModelPlotsUpdater; //Field offset: 0x18
	private readonly PlotSchemeDescription _plotScheme; //Field offset: 0x20

	public BattleLocationPlotsUpdater(GlobalModel globalModel, BattleModel battleModel, LocationDescription locationDescription, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, LocationPlotSpotsModel locationPlotSpotsModel, PhysicsSceneModel physicsSceneModel, IRoomConnection roomConnection, ITargetSubsystem targetSubsystem) { }

	public override void Update() { }

}

