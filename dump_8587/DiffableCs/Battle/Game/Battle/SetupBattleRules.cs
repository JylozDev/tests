namespace Game.Battle;

public static class SetupBattleRules
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ITargetSubsystem targetSubsystem; //Field offset: 0x10
		public BattleModel battleModel; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public LocationCharacterLaunderingDescription characterLaunderingDescription; //Field offset: 0x10
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass1_1() { }

		internal void <RegisterLocationLaunderers>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_2
	{
		public ITargetObject targetObject; //Field offset: 0x10
		public DefaultTalkTargetProvider talkTargetProvider; //Field offset: 0x18
		public <>c__DisplayClass1_1 CS$<>8__locals2; //Field offset: 0x20

		public <>c__DisplayClass1_2() { }

		internal void <RegisterLocationLaunderers>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public BattleModel battleModel; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_1
	{
		public ITargetObject targetObject; //Field offset: 0x10
		public <>c__DisplayClass14_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass14_1() { }

		internal void <SetupMailboxes>b__0() { }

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
		public LocationBarterTraderDescription traderDescription; //Field offset: 0x10
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass3_1() { }

		internal void <RegisterBarterTraders>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public BattleModel battleModel; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_1
	{
		public MapDistrictNameModel mapDistrictNameModel; //Field offset: 0x10
		public <>c__DisplayClass5_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass5_1() { }

		internal void <RegisterMapDistrictNames>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public BattleModel battleModel; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_1
	{
		public BuildingMapMarkerModel markerModel; //Field offset: 0x10
		public <>c__DisplayClass6_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass6_1() { }

		internal void <RegisterMapBuildings>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public ChatsModel chats; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal bool <SetupBattleChat>b__0() { }

		internal void <SetupBattleChat>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public ChatsModel chats; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal bool <SetupPrisonChat>b__0() { }

		internal void <SetupPrisonChat>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public Marker3DNpcModel marker3dModel; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		internal void <SetupCopJob>b__0() { }

	}


	public static void RegisterBarterTraders(BattleModel battleModel, BattleModeDescription battleMode, GlobalModel globalModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public static void RegisterLocationBuyers(BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public static void RegisterLocationHubTrader(GlobalModel globalModel, BattleModel battleModel, BattleNoneBuildingNpcsModel npcsModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, List<IUpdater> battleEntitiesViewUpdatersList, IRoomConnection roomConnectionBattle, IRegisterDisposable registerDisposable) { }

	public static void RegisterLocationLaptop(GlobalModel globalModel, BattleModel battleModel, BattleNoneBuildingNpcsModel npcsModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public static void RegisterLocationLaunderers(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public static void RegisterMapBuildings(BattleModel battleModel, BattleModeDescription battleMode, LocationScreenViewModel locationScreenViewModel, BattleScreenContent content, List<IUpdater> buildingMarkerZoomLevelList, IRegisterDisposable registerDisposable) { }

	public static void RegisterMapDistrictNames(BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	public static void SetupBattleChat(GlobalModel globalModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent, DataModels dataModels, BattleModel battleModel, LocationDescription location, out DataChatMessageSource source) { }

	public static void SetupClanBattleConquestObjects(BattleModel battleModel, BattleModeDescription battleMode, GlobalModel globalModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public static void SetupCopJob(BattleModel battleModel, BattleModeDescription battleMode, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, InputActions inputActions, IRoomConnection roomConnections, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable) { }

	public static void SetupCustomInteractions(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterEntityViews, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public static void SetupCustomizationInteractions(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public static void SetupDamageZones(BattleModel battleModel) { }

	public static void SetupMailboxes(GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, List<IUpdater> battleEntitiesViewUpdatersList, IRegisterDisposable registerDisposable) { }

	public static void SetupPrisonChat(GlobalModel globalModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent, DataModels dataModels, BattleModel battleModel, out DataChatMessageSource source) { }

	public static void SetupRandomStaticGeometryIndexes(Int32[] groupItemIndexes, List<RandomStaticGeometryView> randomStaticGeometryViews) { }

	public static void SetupWaterZones(BattleModel battleModel) { }

}

