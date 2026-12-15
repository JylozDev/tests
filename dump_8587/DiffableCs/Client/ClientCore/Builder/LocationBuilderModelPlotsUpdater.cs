namespace ClientCore.Builder;

public class LocationBuilderModelPlotsUpdater : IClientUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPrimitiveModel`1<MainBuildingDescription>, MainBuildingDescription> <>9__1_0; //Field offset: 0x8
		public static Func<MainBuildingDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> <>9__1_1; //Field offset: 0x10
		public static Func<IPrimitiveModel`1<MainBuildingDescription>, MainBuildingDescription> <>9__1_2; //Field offset: 0x18
		public static Func<MainBuildingDescription, CollidersDescription> <>9__1_3; //Field offset: 0x20
		public static Func<IPrimitiveModel`1<CompoundWallDescription>, CompoundWallDescription> <>9__1_4; //Field offset: 0x28
		public static Func<CompoundWallDescription, CollidersDescription> <>9__1_5; //Field offset: 0x30
		public static Func<IPrimitiveModel`1<CompoundWallDescription>, CompoundWallDescription> <>9__1_6; //Field offset: 0x38
		public static Func<CompoundWallDescription, IReadOnlyList`1<DamageZoneDescription>> <>9__1_7; //Field offset: 0x40
		public static Func<PlotOutbuildingSlotModel, OutbuildingDescription> <>9__1_8; //Field offset: 0x48
		public static Func<OutbuildingDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> <>9__1_9; //Field offset: 0x50
		public static Func<PlotOutbuildingSlotModel, OutbuildingDescription> <>9__1_10; //Field offset: 0x58
		public static Func<OutbuildingDescription, CollidersDescription> <>9__1_11; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		internal MainBuildingDescription <.ctor>b__1_0(IPrimitiveModel<MainBuildingDescription> model) { }

		internal IReadOnlyList<TerrainCarveZoneDescription> <.ctor>b__1_1(MainBuildingDescription description) { }

		internal OutbuildingDescription <.ctor>b__1_10(PlotOutbuildingSlotModel model) { }

		internal CollidersDescription <.ctor>b__1_11(OutbuildingDescription description) { }

		internal MainBuildingDescription <.ctor>b__1_2(IPrimitiveModel<MainBuildingDescription> model) { }

		internal CollidersDescription <.ctor>b__1_3(MainBuildingDescription description) { }

		internal CompoundWallDescription <.ctor>b__1_4(IPrimitiveModel<CompoundWallDescription> model) { }

		internal CollidersDescription <.ctor>b__1_5(CompoundWallDescription description) { }

		internal CompoundWallDescription <.ctor>b__1_6(IPrimitiveModel<CompoundWallDescription> model) { }

		internal IReadOnlyList<DamageZoneDescription> <.ctor>b__1_7(CompoundWallDescription description) { }

		internal OutbuildingDescription <.ctor>b__1_8(PlotOutbuildingSlotModel model) { }

		internal IReadOnlyList<TerrainCarveZoneDescription> <.ctor>b__1_9(OutbuildingDescription description) { }

	}

	private readonly List<IClientUpdater> _updaters; //Field offset: 0x10

	public LocationBuilderModelPlotsUpdater(SettlementModel settlementModel, LocationPlotSpotsModel locationPlotSpotsModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, ILocationBuilderPlotsCollidersModel plotsCollidersModel, ILocationBuilderPlotsDamageZonesModel plotsDamageZonesModel) { }

	public override void Update() { }

}

