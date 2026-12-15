namespace Game.Battle.EntityModel.Plot;

internal class PlotModelUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPrimitiveModel`1<MainBuildingDescription>, MainBuildingDescription> <>9__2_0; //Field offset: 0x8
		public static Func<MainBuildingDescription, BoxColliderDescription[]> <>9__2_1; //Field offset: 0x10
		public static Func<IPrimitiveModel`1<CompoundWallDescription>, CompoundWallDescription> <>9__2_2; //Field offset: 0x18
		public static Func<CompoundWallDescription, BoxColliderDescription[]> <>9__2_3; //Field offset: 0x20
		public static Func<PlotOutbuildingSlotModel, OutbuildingDescription> <>9__2_4; //Field offset: 0x28
		public static Func<OutbuildingDescription, BoxColliderDescription[]> <>9__2_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal MainBuildingDescription <.ctor>b__2_0(IPrimitiveModel<MainBuildingDescription> model) { }

		internal BoxColliderDescription[] <.ctor>b__2_1(MainBuildingDescription description) { }

		internal CompoundWallDescription <.ctor>b__2_2(IPrimitiveModel<CompoundWallDescription> model) { }

		internal BoxColliderDescription[] <.ctor>b__2_3(CompoundWallDescription description) { }

		internal OutbuildingDescription <.ctor>b__2_4(PlotOutbuildingSlotModel model) { }

		internal BoxColliderDescription[] <.ctor>b__2_5(OutbuildingDescription description) { }

	}

	private readonly IClientUpdater _mainBuildingUpdater; //Field offset: 0x10
	private readonly IUpdater _updater; //Field offset: 0x18

	public PlotModelUpdater(PlotEntityModel entityModel, BattleModel battleModel, PlotSlotModel plotSlotModel) { }

	public override void Update() { }

}

