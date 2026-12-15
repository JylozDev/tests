namespace Game.Locations;

public class LocationScreenViewModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LocationScreenView, Boolean> <>9__128_0; //Field offset: 0x8
		public static Func<LocationScreenView, Boolean> <>9__128_1; //Field offset: 0x10
		public static Func<LocationScreenView, Boolean> <>9__128_2; //Field offset: 0x18
		public static Func<LocationScreenView, Boolean> <>9__128_3; //Field offset: 0x20
		public static Func<LocationScreenView, Boolean> <>9__128_4; //Field offset: 0x28
		public static Func<LocationScreenView, Boolean> <>9__128_5; //Field offset: 0x30
		public static Func<LocationScreenView, Boolean> <>9__128_6; //Field offset: 0x38
		public static Func<LocationScreenView, Boolean> <>9__128_7; //Field offset: 0x40
		public static Func<LocationScreenView, Boolean> <>9__128_8; //Field offset: 0x48
		public static Func<LocationScreenView, Boolean> <>9__128_9; //Field offset: 0x50
		public static Func<LocationScreenView, Boolean> <>9__128_10; //Field offset: 0x58
		public static Func<LocationScreenView, Boolean> <>9__128_11; //Field offset: 0x60
		public static Func<LocationScreenView, Boolean> <>9__128_12; //Field offset: 0x68
		public static Func<LocationScreenView, Boolean> <>9__128_13; //Field offset: 0x70
		public static Func<LocationScreenView, Boolean> <>9__128_14; //Field offset: 0x78
		public static Func<LocationScreenView, Boolean> <>9__128_15; //Field offset: 0x80
		public static Func<LocationScreenView, Boolean> <>9__128_16; //Field offset: 0x88
		public static Func<LocationScreenView, Boolean> <>9__128_17; //Field offset: 0x90

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__128_0(LocationScreenView c) { }

		internal bool <.ctor>b__128_1(LocationScreenView c) { }

		internal bool <.ctor>b__128_10(LocationScreenView c) { }

		internal bool <.ctor>b__128_11(LocationScreenView c) { }

		internal bool <.ctor>b__128_12(LocationScreenView c) { }

		internal bool <.ctor>b__128_13(LocationScreenView c) { }

		internal bool <.ctor>b__128_14(LocationScreenView c) { }

		internal bool <.ctor>b__128_15(LocationScreenView c) { }

		internal bool <.ctor>b__128_16(LocationScreenView c) { }

		internal bool <.ctor>b__128_17(LocationScreenView c) { }

		internal bool <.ctor>b__128_2(LocationScreenView c) { }

		internal bool <.ctor>b__128_3(LocationScreenView c) { }

		internal bool <.ctor>b__128_4(LocationScreenView c) { }

		internal bool <.ctor>b__128_5(LocationScreenView c) { }

		internal bool <.ctor>b__128_6(LocationScreenView c) { }

		internal bool <.ctor>b__128_7(LocationScreenView c) { }

		internal bool <.ctor>b__128_8(LocationScreenView c) { }

		internal bool <.ctor>b__128_9(LocationScreenView c) { }

	}

	[CompilerGenerated]
	private readonly MapMeshView <MapMeshView>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Volume <ScenePostProcessingVolume>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RenderersCullingController <RenderersCullingController>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ShadowsCullingController <ShadowsCullingController>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly SoftwareOcclusionCullingController <SoftwareOcclusionCullingController>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly WaterController <WaterController>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly SkyController <SkyController>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly GlobalWindController <GlobalWindController>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly RealtimeLightsController <RealtimeLightsController>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly LensFlareController <LensFlareController>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReflectionProbesCullingController <ReflectionProbesCullingController>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly LightProbesManager <LightProbesManager>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly CopJobView <CopJobView>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly PersonalRepositoryView <PersonalRepositoryView>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TaxPointView <TaxPointView>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TaxCashView <TaxCashView>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly GrassRenderer <GrassRenderer>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly GrassConfig <GrassConfig>k__BackingField; //Field offset: 0x98
	public readonly RenderersCullingDataView[] RenderersCullingViews; //Field offset: 0xA0
	public readonly List<RenderersCullingRoomModel> RenderersCullingRooms; //Field offset: 0xA8
	public readonly RenderersVisibility RenderersVisibility; //Field offset: 0xB0
	public readonly ShadowsCullingDataView[] ShadowsCullingDataViews; //Field offset: 0xB8
	public readonly SoftwareOcclusionCullingData[] SoftwareOcclusionCullingDataViews; //Field offset: 0xC0
	public readonly List<RandomStaticGeometryView> RandomStaticGeometryViews; //Field offset: 0xC8
	public readonly List<LocationHideObjectView> LocationHideObjects; //Field offset: 0xD0
	public readonly List<ParticleEffectView> ParticleEffects; //Field offset: 0xD8
	public readonly List<LocationPlotParticleEffect> PlotParticleEffects; //Field offset: 0xE0
	public readonly List<LocationMapBuildingView> LocationMapBuildings; //Field offset: 0xE8
	public readonly WindowView[] LocationWindows; //Field offset: 0xF0
	public readonly List<CoastlineView> Coastlines; //Field offset: 0xF8
	public readonly List<ClanBorderInfoView> ClanBordersInfo; //Field offset: 0x100
	public readonly List<TrafficLightSystem> TrafficLightSystems; //Field offset: 0x108
	public readonly List<LocationBreakableEffectsSet> LocationBreakableEffectsSets; //Field offset: 0x110
	public readonly List<MapFakeBuildingView> MapFakeBuildingViews; //Field offset: 0x118
	public readonly List<DistrictNameView> DistrictNameView; //Field offset: 0x120
	public readonly List<LocationAlarmView> Alarms; //Field offset: 0x128
	public readonly List<AkRoom> AkRooms; //Field offset: 0x130
	public readonly List<AkRoomPortal> AkRoomPortals; //Field offset: 0x138
	public readonly List<AkEvent> AkEvents; //Field offset: 0x140
	public readonly List<AkSurfaceReflector> AkSurfaceReflectors; //Field offset: 0x148
	public readonly List<ConstraintIslandComponent> LocationConstraintIslands; //Field offset: 0x150
	public readonly List<LocationLeavePointView> LocationLeavePoints; //Field offset: 0x158
	public readonly List<TweenAnimation> SyncAmbientTweenAnimations; //Field offset: 0x160
	public readonly List<SplineAnimate> SyncAmbientSplineAnimations; //Field offset: 0x168
	public readonly List<DialogInteractionView> DialogInteractionViews; //Field offset: 0x170
	public readonly List<DialogInteractionView> PrisonSpitInteractionViews; //Field offset: 0x178
	public readonly List<CustomInteractionView> CustomInteractionViews; //Field offset: 0x180
	public readonly List<LocationMailboxView> MailboxViews; //Field offset: 0x188
	public readonly List<CustomizationInteractionView> CustomizationInteractionViews; //Field offset: 0x190
	public readonly List<MetalDetectorEntityView> MetalDetectorViews; //Field offset: 0x198
	public readonly List<LocationPlotSpotView> LocationPlotSpotView; //Field offset: 0x1A0
	public readonly List<LocationHubTraderViewModel> LocationHubTraders; //Field offset: 0x1A8
	public readonly HashSet<Int32> CombinedWithHubTraderIds; //Field offset: 0x1B0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"material", "settings"})]
	public readonly Dictionary<ValueTuple`2<Material, WireAnimationSettings>, List`1<MeshRenderer>> Wires; //Field offset: 0x1B8
	private readonly Dictionary<Int32, RenderersCullingRoomModel> _cullingRoomsByEntityId; //Field offset: 0x1C0
	private readonly Dictionary<Int32, NpcView> _npcViews; //Field offset: 0x1C8
	private readonly Dictionary<Int32, LaptopView> _npcLaptopViews; //Field offset: 0x1D0
	private readonly Dictionary<Int32, BuyerView> _buyerViews; //Field offset: 0x1D8
	private readonly Dictionary<Int32, CashLootNodeView> _cashLootNodeView; //Field offset: 0x1E0
	private readonly Dictionary<Int32, SafeDoorView> _safeDoorViews; //Field offset: 0x1E8
	private readonly Dictionary<Int32, SafeClosePanelView> _safeClosePanelViews; //Field offset: 0x1F0
	private readonly Dictionary<Int32, DoorEntityView> _doorEntityViews; //Field offset: 0x1F8
	private readonly Dictionary<Int32, LootObjectView> _lootObjectViews; //Field offset: 0x200
	private readonly Dictionary<Int32, TargetObjectView> _lootableTargetObjectViews; //Field offset: 0x208
	private readonly Dictionary<Int32, LocationContainerEntityView> _containerViews; //Field offset: 0x210
	private readonly Dictionary<Int32, LocationAccessEntityView> _accessEntityViews; //Field offset: 0x218
	private readonly Dictionary<String, List`1<LocationBreakableCollider>> _breakableColliderSets; //Field offset: 0x220
	private readonly Dictionary<Int32, CargoSellerView> _locationCargoSellerViews; //Field offset: 0x228
	private readonly Dictionary<Int32, KinematicObjectsControllerView> _locationKinematicObjectsControllerViews; //Field offset: 0x230
	private readonly Dictionary<Int32, VehicleSpawnerView> _locationVehicleSpawnerViews; //Field offset: 0x238
	private readonly Dictionary<Int32, LightedView> _locationEntityLightedViews; //Field offset: 0x240
	private readonly Dictionary<Int32, CashWithdrawalEntityView> _locationCashWithdrawalEntityViews; //Field offset: 0x248
	private readonly Dictionary<Int32, RouletteView> _locationRouletteEntityViews; //Field offset: 0x250
	private readonly Dictionary<Int32, LocationDefenseBlockEntityView> _locationDefenseBlockViews; //Field offset: 0x258
	private readonly Dictionary<Int32, PointOfInterestEntityView> _pointOfInterestEntityViews; //Field offset: 0x260
	private readonly Dictionary<String, ClanBattleConquestObjectView> _clanBattleObjectViews; //Field offset: 0x268
	private readonly Dictionary<Int32, LootNodeView> _locationLootNodeViews; //Field offset: 0x270
	private readonly Dictionary<Int32, CumulativeChargerView> _locationCumulativeChargerViews; //Field offset: 0x278
	private readonly Dictionary<Int32, LocationCargoView> _locationCargoViews; //Field offset: 0x280
	private readonly Dictionary<Int32, CameraEntityView> _locationCameraViews; //Field offset: 0x288
	private readonly Dictionary<Int32, SecurityPanelEntityView> _locationPanelsViews; //Field offset: 0x290
	private readonly Dictionary<Int32, CargoExchangerView> _locationCargoExchangerViews; //Field offset: 0x298
	private readonly Dictionary<Int32, BarterTraderView> _locationBarterTraderViews; //Field offset: 0x2A0
	private readonly Dictionary<Int32, CharacterLaundererView> _locationCharacterLaundererViews; //Field offset: 0x2A8
	private readonly Dictionary<Int32, TattooMasterView> _locationTattooUnlockViews; //Field offset: 0x2B0
	private readonly Dictionary<Int32, PrisonEscapeView> _locationPrisonEscapeViews; //Field offset: 0x2B8
	private readonly Dictionary<Int32, LocationEventCargoContainerView> _locationEventCargoContainerViews; //Field offset: 0x2C0
	private readonly Dictionary<Int32, RefillAmmoView> _refillAmmoPointViews; //Field offset: 0x2C8
	private readonly Dictionary<Int32, HoldingCellView> _holdingCellViews; //Field offset: 0x2D0
	private readonly Dictionary<Int32, LocationCashWithdrawalDescription> _cashWithdrawalByNpcEntityId; //Field offset: 0x2D8
	private readonly Dictionary<Int32, LocationCashWithdrawalDescription> _cashWithdrawalByContainerEntityId; //Field offset: 0x2E0
	private readonly Dictionary<Int32, LocationBankManagerDescription> _bankManagerByNpcEntityId; //Field offset: 0x2E8

	public CopJobView CopJobView
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GlobalWindController GlobalWindController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrassConfig GrassConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GrassRenderer GrassRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LensFlareController LensFlareController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LightProbesManager LightProbesManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MapMeshView MapMeshView
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PersonalRepositoryView PersonalRepositoryView
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealtimeLightsController RealtimeLightsController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReflectionProbesCullingController ReflectionProbesCullingController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RenderersCullingController RenderersCullingController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Volume ScenePostProcessingVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShadowsCullingController ShadowsCullingController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkyController SkyController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SoftwareOcclusionCullingController SoftwareOcclusionCullingController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TaxCashView TaxCashView
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TaxPointView TaxPointView
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WaterController WaterController
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationScreenViewModel(SceneContent<LocationScreenView>[] scenesContents, LocationDescription location) { }

	[CompilerGenerated]
	public CopJobView get_CopJobView() { }

	[CompilerGenerated]
	public GlobalWindController get_GlobalWindController() { }

	[CompilerGenerated]
	public GrassConfig get_GrassConfig() { }

	[CompilerGenerated]
	public GrassRenderer get_GrassRenderer() { }

	[CompilerGenerated]
	public LensFlareController get_LensFlareController() { }

	[CompilerGenerated]
	public LightProbesManager get_LightProbesManager() { }

	[CompilerGenerated]
	public MapMeshView get_MapMeshView() { }

	[CompilerGenerated]
	public PersonalRepositoryView get_PersonalRepositoryView() { }

	[CompilerGenerated]
	public RealtimeLightsController get_RealtimeLightsController() { }

	[CompilerGenerated]
	public ReflectionProbesCullingController get_ReflectionProbesCullingController() { }

	[CompilerGenerated]
	public RenderersCullingController get_RenderersCullingController() { }

	[CompilerGenerated]
	public Volume get_ScenePostProcessingVolume() { }

	[CompilerGenerated]
	public ShadowsCullingController get_ShadowsCullingController() { }

	[CompilerGenerated]
	public SkyController get_SkyController() { }

	[CompilerGenerated]
	public SoftwareOcclusionCullingController get_SoftwareOcclusionCullingController() { }

	[CompilerGenerated]
	public TaxCashView get_TaxCashView() { }

	[CompilerGenerated]
	public TaxPointView get_TaxPointView() { }

	[CompilerGenerated]
	public WaterController get_WaterController() { }

	public LocationAccessEntityView GetAccessEntityView(int entityId) { }

	public BarterTraderView GetBarterTrader(LocationBarterTraderDescription description) { }

	public List<LocationBreakableCollider> GetBreakableColliderSet(string setId) { }

	public CameraEntityView GetCamera(LocationCameraDescription description) { }

	public CargoExchangerView GetCargoExchanger(LocationCargoExchangerDescription description) { }

	public CargoSellerView GetCargoSell(int entityId) { }

	public CharacterLaundererView GetCharacterLaundererView(LocationCharacterLaunderingDescription description) { }

	public LocationContainerEntityView GetContainerView(int entityId) { }

	public CumulativeChargerView GetCumulativeChargerView(int entityId) { }

	public DoorEntityView GetDoorEntityView(int entityId) { }

	public HoldingCellView GetHoldingCellView(int entityId) { }

	public KinematicObjectsControllerView GetKinematicObjectsControllerView(int entityId) { }

	public LocationDefenseBlockEntityView GetLocationDefenseBlockEntityView(int entityId) { }

	public TargetObjectView GetLootableTargetObjectView(int entityId) { }

	public LootNodeView GetLootNodeView(int entityId) { }

	public LootObjectView GetLootObjectView(int entityId) { }

	public PrisonEscapeView GetPrisonEscape(LocationPrisonEscapeDescription description) { }

	public RefillAmmoView GetRefillAmmoView(int entityId) { }

	public RouletteView GetRouletteView(LocationRouletteDescription description) { }

	public SafeClosePanelView GetSafeClosePanelView(int entityId) { }

	public SafeDoorView GetSafeDoorView(int entityId) { }

	public SecurityPanelEntityView GetSecurityPanel(LocationPanelDescription description) { }

	public TattooMasterView GetTattooUnlock(LocationTattooUnlockDescription description) { }

	public bool IsCombinedWithHubTrader(int entityId) { }

	private List<RenderersCullingRoomModel> MergeRenderersCullingRooms(List<RenderersCullingDataView> renderersCullingViews) { }

	public bool TryGetBankManagerDescription(LocationNpcDescription npc, out LocationBankManagerDescription description) { }

	public bool TryGetBuyerView(int entityId, out BuyerView buyerView) { }

	public bool TryGetCargoView(int entityId, out LocationCargoView cargoView) { }

	public bool TryGetCashLootNodeView(int entityId, out CashLootNodeView cashLootNodeView) { }

	public bool TryGetCashWithdrawalDescription(LocationContainerDescription container, out LocationCashWithdrawalDescription description) { }

	public bool TryGetCashWithdrawalDescription(LocationNpcDescription npc, out LocationCashWithdrawalDescription description) { }

	public bool TryGetCashWithdrawalView(LocationCashWithdrawalDescription locationCashWithdrawalDescription, out CashWithdrawalEntityView cashWithdrawalView) { }

	public bool TryGetClanBattleObject(ClanConquestObjectTypeDescription description, out ClanBattleConquestObjectView view) { }

	public bool TryGetCullingRoom(int entityId, out RenderersCullingRoomModel roomModel) { }

	public bool TryGetKinematicObjectsControllerView(int entityId, out KinematicObjectsControllerView result) { }

	public bool TryGetLaptopNpcView(LocationNpcDescription locationNpcDescription, out LaptopView npcLaptopView) { }

	public bool TryGetLightedView(int entityId, out LightedView result) { }

	public bool TryGetNpcView(LocationNpcDescription locationNpcDescription, out NpcView npcView) { }

	public bool TryGetPointOfInterestEntityView(int entityId, out PointOfInterestEntityView entityView) { }

	public bool TryGetVehicleSpawnerView(int entityId, out VehicleSpawnerView result) { }

}

