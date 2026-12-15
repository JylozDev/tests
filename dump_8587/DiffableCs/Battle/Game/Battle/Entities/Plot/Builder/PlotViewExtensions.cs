namespace Game.Battle.Entities.Plot.Builder;

public static class PlotViewExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public ITargetObject targetObject; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <RegisterMailboxView>b__0() { }

	}


	public static void RegisterArchitectTableBuilderPanelView(LocationPlotBuilderPanelView builderPanelView, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, int plotId, int architectTableEntityId, LocalizedString hintHeader, IRegisterDisposable registerDisposable) { }

	public static void RegisterBuilderPanelView(LocationPlotBuilderPanelView builderPanelView, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, int entityId, int furnitureEntityId, LocalizedString hintHeader, MapMarkerType mapMarkerType, CodexDescription codexPage, IRegisterDisposable registerDisposable, List<IUpdater> updaters, bool addFirstLookMarker) { }

	public static void RegisterCarBenchesView(CarBenchView carView, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, PlotModel plotModel, LocationGarageDescription<PlotCarSlotDescription> description, InputActions inputActions, IRoomConnection battleRoomConnection, IRegisterDisposable registerDisposable, List<IUpdater> updaters, bool addFirstLookMarker) { }

	public static void RegisterCustomizationInteractionView(CustomizationInteractionView view, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationNpcDescription locationNpc, IRegisterDisposable registerDisposable) { }

	public static void RegisterDefenseBlockView(int privateDefenseBlockId, int publicDefenseBlockId, PlotDefenseBlockView view, DefenseBlockPublicModel publicDefenseBlock, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent content, ITargetSubsystem targetSubsystem, IRegisterDisposable disposable, List<IUpdater> updaters, bool addFirstLookMarker, ITargetObject targetObject) { }

	public static void RegisterHelicopterBenchesView(HelicopterBenchView helicopterView, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, PlotModel plotModel, int plotEntityId, LocationGarageDescription<PlotHelicopterSlotDescription> description, InputActions inputActions, IRoomConnection battleRoomConnection, IRegisterDisposable registerDisposable, List<IUpdater> updaters, bool addFirstLookMarker) { }

	public static void RegisterLaptopView(LaptopView view, ITargetSubsystem targetSubsystem, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, LocationNpcDescription laptop, IRegisterDisposable registerDisposable) { }

	public static void RegisterMailboxView(LocationMailboxView view, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, int plotEntityId, IRegisterDisposable registerDisposable, List<IUpdater> updaters) { }

	public static void RegisterPlanningBoardView(LocationPlanningBoardView view, ITargetSubsystem targetSubsystem, GlobalModel globalModel, BattleModel battleModel, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, int plotEntityId, int planningBoardEntityId, IRegisterDisposable registerDisposable) { }

	public static void TryAddFirstLookMarker(BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, Vector3 position, HashSet<Collider> colliders, List<IUpdater> updaters, bool addFirstLookMarker) { }

}

