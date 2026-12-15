namespace Game.Locations;

[DisallowMultipleComponent]
public class LocationScreenView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private MapMeshView <MapMeshView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<LocationHideObjectView> <LocationHideObjects>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<ParticleEffectView> <ParticleEffects>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<LocationPlotParticleEffect> <PlotParticleEffects>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private List<LocationMapBuildingView> <LocationMapBuildings>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<LootNodeView> <LocationLootNodes>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private List<LocationCargoView> <LocationCargoSlots>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<NpcView> <LocationNpcs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<LaptopView> <LocationLaptopNpcs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private List<RandomStaticGeometryView> <RandomStaticGeometryViews>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<BuyerView> <LocationBuyer>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<CashLootNodeView> <LocationCashLootNode>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private List<LocationWindowView> <LocationWindows>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private List<CoastlineView> <Coastlines>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private List<ClanBorderInfoView> <ClanBordersInfo>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Volume <ScenePostProcessingVolume>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private RenderersCullingController <RenderersCullingController>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private RenderersCullingDataView <RenderersCullingViews>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private ShadowsCullingController <ShadowsCullingController>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private ShadowsCullingDataView <ShadowsCullingDataView>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private SoftwareOcclusionCullingController <SoftwareOcclusionCullingController>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private SoftwareOcclusionCullingDataView <SoftwareOcclusionCullingDataView>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private WaterController <WaterController>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private SkyController <SkyController>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private GlobalWindController <GlobalWindController>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private RealtimeLightsController <RealtimeLightsController>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private LensFlareController <LensFlareController>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private ReflectionProbesCullingController <ReflectionProbesCullingController>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private LightProbesManager <LightProbesManager>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<KinematicObjectsControllerView> <LocationKinematicObjectsControllers>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<SafeDoorView> <LocationSafeDoorViews>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<SafeClosePanelView> <LocationSafeClosePanelViews>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<DoorEntityView> <LocationDoorViews>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<LootObjectView> <LocationLootObjects>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<TargetObjectView> <LocationLootableTargetObjects>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private List<LocationContainerEntityView> <LocationContainers>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private List<LocationAccessEntityView> <LocationAccessEntities>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<LocationEventCargoContainerView> <CargoContainers>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[SerializeField]
	private List<TrafficLightSystem> <TrafficLightSystems>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private List<LocationBreakableCollidersSet> <LocationBreakableColliderSets>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private List<LocationBreakableEffectsSet> <LocationBreakableEffectsSets>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private List<MapFakeBuildingView> <MapFakeBuildingViews>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<CargoSellerView> <LocationCargoSellerViews>k__BackingField; //Field offset: 0x170
	[SerializeField]
	public EntityViewList<TattooMasterView> TattooUnlockViews; //Field offset: 0x178
	[SerializeField]
	public List<LocationPrisonEscapeView> PrisonEscapeViews; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<CumulativeChargerView> <LocationCumulativeChargerViews>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[SerializeField]
	private List<DistrictNameView> <DistrictNameView>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private List<LocationAlarmView> <Alarms>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private List<AkRoom> <AkRooms>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private List<AkRoomPortal> <AkRoomPortals>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private List<AkEvent> <AkEvents>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[SerializeField]
	private List<AkSurfaceReflector> <AkSurfaceReflectors>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[SerializeField]
	private List<ConstraintIslandComponent> <LocationConstraintIslands>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[SerializeField]
	private List<LocationLeavePointView> <LocationLeavePoints>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	private CopJobView <CopJobView>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<HoldingCellView> <HoldingCellViews>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	private TaxPointView <TaxPointView>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[SerializeField]
	private TaxCashView <TaxCashView>k__BackingField; //Field offset: 0x1E8
	[SerializeField]
	public TweenAnimation[] SyncAmbientTweenAnimations; //Field offset: 0x1F0
	[SerializeField]
	public SplineAnimate[] SyncAmbientSplineAnimations; //Field offset: 0x1F8
	[SerializeField]
	public EntityViewList<RefillAmmoView> LocationRefillAmmoPointViews; //Field offset: 0x200
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<VehicleSpawnerView> <LocationVehicleSpawnerViews>k__BackingField; //Field offset: 0x208
	[SerializeField]
	public List<MetalDetectorEntityView> MetalDetectorViews; //Field offset: 0x210
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<LightedView> <LocationEntityLightedViews>k__BackingField; //Field offset: 0x218
	[SerializeField]
	public List<ClanBattleConquestObjectView> ClanBattleObjectViews; //Field offset: 0x220
	[SerializeField]
	public List<String> ClanBattleObjectTypes; //Field offset: 0x228
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<CameraEntityView> <LocationCameraViews>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<SecurityPanelEntityView> <LocationPanelViews>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<CargoExchangerView> <LocationCargoExchangerViews>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<BarterTraderView> <LocationBarterTraderViews>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<CharacterLaundererView> <LocationCharacterLaundererViews>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	[SerializeField]
	private PersonalRepositoryView <PersonalRepositoryView>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	[SerializeField]
	private List<LocationHubTraderView> <LocationHubTraderViews>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	[SerializeField]
	private List<DialogInteractionView> <DialogInteractionViews>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	[SerializeField]
	private List<DialogInteractionView> <PrisonSpitInteractionViews>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	[SerializeField]
	private List<CustomInteractionView> <CustomInteractionViews>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	[SerializeField]
	private List<LocationMailboxView> <MailboxViews>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	[SerializeField]
	private List<CustomizationInteractionView> <CustomizationInteractionViews>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	[SerializeField]
	private GrassRenderer <GrassRenderer>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	[SerializeField]
	private GrassConfig <GrassConfig>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	[SerializeField]
	private List<LocationPlotSpotView> <LocationPlotSpotView>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	[SerializeField]
	private List<LocationWiresView> <LocationWiresView>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<CashWithdrawalEntityView> <LocationCashWithdrawalViews>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	[SerializeField]
	private EntityViewList<RouletteView> <LocationRouletteViews>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	[SerializeField]
	private List<LocationDefenseBlockEntityView> <LocationDefenseBlockEntityViews>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	[SerializeField]
	private List<PointOfInterestEntityView> <PointOfInterestEntityViews>k__BackingField; //Field offset: 0x2C8

	public List<AkEvent> AkEvents
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<AkRoomPortal> AkRoomPortals
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<AkRoom> AkRooms
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<AkSurfaceReflector> AkSurfaceReflectors
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<LocationAlarmView> Alarms
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private EntityViewList<LocationEventCargoContainerView> CargoContainers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<ClanBorderInfoView> ClanBordersInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<CoastlineView> Coastlines
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public CopJobView CopJobView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private List<CustomInteractionView> CustomInteractionViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<CustomizationInteractionView> CustomizationInteractionViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<DialogInteractionView> DialogInteractionViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<DistrictNameView> DistrictNameView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GlobalWindController GlobalWindController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[CanBeNull]
	public GrassConfig GrassConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public GrassRenderer GrassRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private EntityViewList<HoldingCellView> HoldingCellViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public LensFlareController LensFlareController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public LightProbesManager LightProbesManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private List<LocationAccessEntityView> LocationAccessEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<BarterTraderView> LocationBarterTraderViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationBreakableCollidersSet> LocationBreakableColliderSets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationBreakableEffectsSet> LocationBreakableEffectsSets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<BuyerView> LocationBuyer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EntityViewList<CameraEntityView> LocationCameraViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<CargoExchangerView> LocationCargoExchangerViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<CargoSellerView> LocationCargoSellerViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationCargoView> LocationCargoSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EntityViewList<CashLootNodeView> LocationCashLootNode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EntityViewList<CashWithdrawalEntityView> LocationCashWithdrawalViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<CharacterLaundererView> LocationCharacterLaundererViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public List<ConstraintIslandComponent> LocationConstraintIslands
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private List<LocationContainerEntityView> LocationContainers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<CumulativeChargerView> LocationCumulativeChargerViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationDefenseBlockEntityView> LocationDefenseBlockEntityViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<DoorEntityView> LocationDoorViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<LightedView> LocationEntityLightedViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationHideObjectView> LocationHideObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<LocationHubTraderView> LocationHubTraderViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<KinematicObjectsControllerView> LocationKinematicObjectsControllers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<LaptopView> LocationLaptopNpcs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public List<LocationLeavePointView> LocationLeavePoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private EntityViewList<TargetObjectView> LocationLootableTargetObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<LootNodeView> LocationLootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EntityViewList<LootObjectView> LocationLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationMapBuildingView> LocationMapBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EntityViewList<NpcView> LocationNpcs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EntityViewList<SecurityPanelEntityView> LocationPanelViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationPlotSpotView> LocationPlotSpotView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<RouletteView> LocationRouletteViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<SafeClosePanelView> LocationSafeClosePanelViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<SafeDoorView> LocationSafeDoorViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EntityViewList<VehicleSpawnerView> LocationVehicleSpawnerViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationWindowView> LocationWindows
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private List<LocationWiresView> LocationWiresView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<LocationMailboxView> MailboxViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<MapFakeBuildingView> MapFakeBuildingViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public MapMeshView MapMeshView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private List<ParticleEffectView> ParticleEffects
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PersonalRepositoryView PersonalRepositoryView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private List<LocationPlotParticleEffect> PlotParticleEffects
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<PointOfInterestEntityView> PointOfInterestEntityViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<DialogInteractionView> PrisonSpitInteractionViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public List<RandomStaticGeometryView> RandomStaticGeometryViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealtimeLightsController RealtimeLightsController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public ReflectionProbesCullingController ReflectionProbesCullingController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public RenderersCullingController RenderersCullingController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public RenderersCullingDataView RenderersCullingViews
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Volume ScenePostProcessingVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public ShadowsCullingController ShadowsCullingController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public ShadowsCullingDataView ShadowsCullingDataView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public SkyController SkyController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public SoftwareOcclusionCullingController SoftwareOcclusionCullingController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public SoftwareOcclusionCullingDataView SoftwareOcclusionCullingDataView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public TaxCashView TaxCashView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public TaxPointView TaxPointView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private List<TrafficLightSystem> TrafficLightSystems
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public WaterController WaterController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public LocationScreenView() { }

	[CompilerGenerated]
	public List<AkEvent> get_AkEvents() { }

	[CompilerGenerated]
	public List<AkRoomPortal> get_AkRoomPortals() { }

	[CompilerGenerated]
	public List<AkRoom> get_AkRooms() { }

	[CompilerGenerated]
	public List<AkSurfaceReflector> get_AkSurfaceReflectors() { }

	[CompilerGenerated]
	public List<LocationAlarmView> get_Alarms() { }

	[CompilerGenerated]
	public EntityViewList<LocationEventCargoContainerView> get_CargoContainers() { }

	[CompilerGenerated]
	public List<ClanBorderInfoView> get_ClanBordersInfo() { }

	[CompilerGenerated]
	public List<CoastlineView> get_Coastlines() { }

	[CompilerGenerated]
	public CopJobView get_CopJobView() { }

	[CompilerGenerated]
	public List<CustomInteractionView> get_CustomInteractionViews() { }

	[CompilerGenerated]
	public List<CustomizationInteractionView> get_CustomizationInteractionViews() { }

	[CompilerGenerated]
	public List<DialogInteractionView> get_DialogInteractionViews() { }

	[CompilerGenerated]
	public List<DistrictNameView> get_DistrictNameView() { }

	[CompilerGenerated]
	public GlobalWindController get_GlobalWindController() { }

	[CompilerGenerated]
	public GrassConfig get_GrassConfig() { }

	[CompilerGenerated]
	public GrassRenderer get_GrassRenderer() { }

	[CompilerGenerated]
	public EntityViewList<HoldingCellView> get_HoldingCellViews() { }

	[CompilerGenerated]
	public LensFlareController get_LensFlareController() { }

	[CompilerGenerated]
	public LightProbesManager get_LightProbesManager() { }

	[CompilerGenerated]
	public List<LocationAccessEntityView> get_LocationAccessEntities() { }

	[CompilerGenerated]
	public EntityViewList<BarterTraderView> get_LocationBarterTraderViews() { }

	[CompilerGenerated]
	public List<LocationBreakableCollidersSet> get_LocationBreakableColliderSets() { }

	[CompilerGenerated]
	public List<LocationBreakableEffectsSet> get_LocationBreakableEffectsSets() { }

	[CompilerGenerated]
	public EntityViewList<BuyerView> get_LocationBuyer() { }

	[CompilerGenerated]
	public EntityViewList<CameraEntityView> get_LocationCameraViews() { }

	[CompilerGenerated]
	public EntityViewList<CargoExchangerView> get_LocationCargoExchangerViews() { }

	[CompilerGenerated]
	public EntityViewList<CargoSellerView> get_LocationCargoSellerViews() { }

	[CompilerGenerated]
	public List<LocationCargoView> get_LocationCargoSlots() { }

	[CompilerGenerated]
	public EntityViewList<CashLootNodeView> get_LocationCashLootNode() { }

	[CompilerGenerated]
	public EntityViewList<CashWithdrawalEntityView> get_LocationCashWithdrawalViews() { }

	[CompilerGenerated]
	public EntityViewList<CharacterLaundererView> get_LocationCharacterLaundererViews() { }

	[CompilerGenerated]
	public List<ConstraintIslandComponent> get_LocationConstraintIslands() { }

	[CompilerGenerated]
	public List<LocationContainerEntityView> get_LocationContainers() { }

	[CompilerGenerated]
	public EntityViewList<CumulativeChargerView> get_LocationCumulativeChargerViews() { }

	[CompilerGenerated]
	public List<LocationDefenseBlockEntityView> get_LocationDefenseBlockEntityViews() { }

	[CompilerGenerated]
	public EntityViewList<DoorEntityView> get_LocationDoorViews() { }

	[CompilerGenerated]
	public EntityViewList<LightedView> get_LocationEntityLightedViews() { }

	[CompilerGenerated]
	public List<LocationHideObjectView> get_LocationHideObjects() { }

	[CompilerGenerated]
	public List<LocationHubTraderView> get_LocationHubTraderViews() { }

	[CompilerGenerated]
	public EntityViewList<KinematicObjectsControllerView> get_LocationKinematicObjectsControllers() { }

	[CompilerGenerated]
	public EntityViewList<LaptopView> get_LocationLaptopNpcs() { }

	[CompilerGenerated]
	public List<LocationLeavePointView> get_LocationLeavePoints() { }

	[CompilerGenerated]
	public EntityViewList<TargetObjectView> get_LocationLootableTargetObjects() { }

	[CompilerGenerated]
	public EntityViewList<LootNodeView> get_LocationLootNodes() { }

	[CompilerGenerated]
	public EntityViewList<LootObjectView> get_LocationLootObjects() { }

	[CompilerGenerated]
	public List<LocationMapBuildingView> get_LocationMapBuildings() { }

	[CompilerGenerated]
	public EntityViewList<NpcView> get_LocationNpcs() { }

	[CompilerGenerated]
	public EntityViewList<SecurityPanelEntityView> get_LocationPanelViews() { }

	[CompilerGenerated]
	public List<LocationPlotSpotView> get_LocationPlotSpotView() { }

	[CompilerGenerated]
	public EntityViewList<RouletteView> get_LocationRouletteViews() { }

	[CompilerGenerated]
	public EntityViewList<SafeClosePanelView> get_LocationSafeClosePanelViews() { }

	[CompilerGenerated]
	public EntityViewList<SafeDoorView> get_LocationSafeDoorViews() { }

	[CompilerGenerated]
	public EntityViewList<VehicleSpawnerView> get_LocationVehicleSpawnerViews() { }

	[CompilerGenerated]
	public List<LocationWindowView> get_LocationWindows() { }

	[CompilerGenerated]
	public List<LocationWiresView> get_LocationWiresView() { }

	[CompilerGenerated]
	public List<LocationMailboxView> get_MailboxViews() { }

	[CompilerGenerated]
	public List<MapFakeBuildingView> get_MapFakeBuildingViews() { }

	[CompilerGenerated]
	public MapMeshView get_MapMeshView() { }

	[CompilerGenerated]
	public List<ParticleEffectView> get_ParticleEffects() { }

	[CompilerGenerated]
	public PersonalRepositoryView get_PersonalRepositoryView() { }

	[CompilerGenerated]
	public List<LocationPlotParticleEffect> get_PlotParticleEffects() { }

	[CompilerGenerated]
	public List<PointOfInterestEntityView> get_PointOfInterestEntityViews() { }

	[CompilerGenerated]
	public List<DialogInteractionView> get_PrisonSpitInteractionViews() { }

	[CompilerGenerated]
	public List<RandomStaticGeometryView> get_RandomStaticGeometryViews() { }

	[CompilerGenerated]
	public RealtimeLightsController get_RealtimeLightsController() { }

	[CompilerGenerated]
	public ReflectionProbesCullingController get_ReflectionProbesCullingController() { }

	[CompilerGenerated]
	public RenderersCullingController get_RenderersCullingController() { }

	[CompilerGenerated]
	public RenderersCullingDataView get_RenderersCullingViews() { }

	[CompilerGenerated]
	public Volume get_ScenePostProcessingVolume() { }

	[CompilerGenerated]
	public ShadowsCullingController get_ShadowsCullingController() { }

	[CompilerGenerated]
	public ShadowsCullingDataView get_ShadowsCullingDataView() { }

	[CompilerGenerated]
	public SkyController get_SkyController() { }

	[CompilerGenerated]
	public SoftwareOcclusionCullingController get_SoftwareOcclusionCullingController() { }

	[CompilerGenerated]
	public SoftwareOcclusionCullingDataView get_SoftwareOcclusionCullingDataView() { }

	[CompilerGenerated]
	public TaxCashView get_TaxCashView() { }

	[CompilerGenerated]
	public TaxPointView get_TaxPointView() { }

	[CompilerGenerated]
	public List<TrafficLightSystem> get_TrafficLightSystems() { }

	[CompilerGenerated]
	public WaterController get_WaterController() { }

	[CompilerGenerated]
	public void set_AkEvents(List<AkEvent> value) { }

	[CompilerGenerated]
	public void set_AkRoomPortals(List<AkRoomPortal> value) { }

	[CompilerGenerated]
	public void set_AkRooms(List<AkRoom> value) { }

	[CompilerGenerated]
	public void set_AkSurfaceReflectors(List<AkSurfaceReflector> value) { }

	[CompilerGenerated]
	public void set_Alarms(List<LocationAlarmView> value) { }

	[CompilerGenerated]
	private void set_CargoContainers(EntityViewList<LocationEventCargoContainerView> value) { }

	[CompilerGenerated]
	private void set_ClanBordersInfo(List<ClanBorderInfoView> value) { }

	[CompilerGenerated]
	private void set_Coastlines(List<CoastlineView> value) { }

	[CompilerGenerated]
	public void set_CopJobView(CopJobView value) { }

	[CompilerGenerated]
	private void set_CustomInteractionViews(List<CustomInteractionView> value) { }

	[CompilerGenerated]
	private void set_CustomizationInteractionViews(List<CustomizationInteractionView> value) { }

	[CompilerGenerated]
	private void set_DialogInteractionViews(List<DialogInteractionView> value) { }

	[CompilerGenerated]
	private void set_DistrictNameView(List<DistrictNameView> value) { }

	[CompilerGenerated]
	public void set_GlobalWindController(GlobalWindController value) { }

	[CompilerGenerated]
	public void set_GrassConfig(GrassConfig value) { }

	[CompilerGenerated]
	public void set_GrassRenderer(GrassRenderer value) { }

	[CompilerGenerated]
	private void set_HoldingCellViews(EntityViewList<HoldingCellView> value) { }

	[CompilerGenerated]
	public void set_LensFlareController(LensFlareController value) { }

	[CompilerGenerated]
	public void set_LightProbesManager(LightProbesManager value) { }

	[CompilerGenerated]
	private void set_LocationAccessEntities(List<LocationAccessEntityView> value) { }

	[CompilerGenerated]
	private void set_LocationBarterTraderViews(EntityViewList<BarterTraderView> value) { }

	[CompilerGenerated]
	private void set_LocationBreakableColliderSets(List<LocationBreakableCollidersSet> value) { }

	[CompilerGenerated]
	private void set_LocationBreakableEffectsSets(List<LocationBreakableEffectsSet> value) { }

	[CompilerGenerated]
	private void set_LocationBuyer(EntityViewList<BuyerView> value) { }

	[CompilerGenerated]
	private void set_LocationCameraViews(EntityViewList<CameraEntityView> value) { }

	[CompilerGenerated]
	private void set_LocationCargoExchangerViews(EntityViewList<CargoExchangerView> value) { }

	[CompilerGenerated]
	private void set_LocationCargoSellerViews(EntityViewList<CargoSellerView> value) { }

	[CompilerGenerated]
	private void set_LocationCargoSlots(List<LocationCargoView> value) { }

	[CompilerGenerated]
	private void set_LocationCashLootNode(EntityViewList<CashLootNodeView> value) { }

	[CompilerGenerated]
	private void set_LocationCashWithdrawalViews(EntityViewList<CashWithdrawalEntityView> value) { }

	[CompilerGenerated]
	private void set_LocationCharacterLaundererViews(EntityViewList<CharacterLaundererView> value) { }

	[CompilerGenerated]
	public void set_LocationConstraintIslands(List<ConstraintIslandComponent> value) { }

	[CompilerGenerated]
	private void set_LocationContainers(List<LocationContainerEntityView> value) { }

	[CompilerGenerated]
	private void set_LocationCumulativeChargerViews(EntityViewList<CumulativeChargerView> value) { }

	[CompilerGenerated]
	private void set_LocationDefenseBlockEntityViews(List<LocationDefenseBlockEntityView> value) { }

	[CompilerGenerated]
	private void set_LocationDoorViews(EntityViewList<DoorEntityView> value) { }

	[CompilerGenerated]
	private void set_LocationEntityLightedViews(EntityViewList<LightedView> value) { }

	[CompilerGenerated]
	private void set_LocationHideObjects(List<LocationHideObjectView> value) { }

	[CompilerGenerated]
	private void set_LocationHubTraderViews(List<LocationHubTraderView> value) { }

	[CompilerGenerated]
	private void set_LocationKinematicObjectsControllers(EntityViewList<KinematicObjectsControllerView> value) { }

	[CompilerGenerated]
	private void set_LocationLaptopNpcs(EntityViewList<LaptopView> value) { }

	[CompilerGenerated]
	public void set_LocationLeavePoints(List<LocationLeavePointView> value) { }

	[CompilerGenerated]
	private void set_LocationLootableTargetObjects(EntityViewList<TargetObjectView> value) { }

	[CompilerGenerated]
	private void set_LocationLootNodes(EntityViewList<LootNodeView> value) { }

	[CompilerGenerated]
	private void set_LocationLootObjects(EntityViewList<LootObjectView> value) { }

	[CompilerGenerated]
	private void set_LocationMapBuildings(List<LocationMapBuildingView> value) { }

	[CompilerGenerated]
	private void set_LocationNpcs(EntityViewList<NpcView> value) { }

	[CompilerGenerated]
	private void set_LocationPanelViews(EntityViewList<SecurityPanelEntityView> value) { }

	[CompilerGenerated]
	private void set_LocationPlotSpotView(List<LocationPlotSpotView> value) { }

	[CompilerGenerated]
	private void set_LocationRouletteViews(EntityViewList<RouletteView> value) { }

	[CompilerGenerated]
	private void set_LocationSafeClosePanelViews(EntityViewList<SafeClosePanelView> value) { }

	[CompilerGenerated]
	private void set_LocationSafeDoorViews(EntityViewList<SafeDoorView> value) { }

	[CompilerGenerated]
	private void set_LocationVehicleSpawnerViews(EntityViewList<VehicleSpawnerView> value) { }

	[CompilerGenerated]
	private void set_LocationWindows(List<LocationWindowView> value) { }

	[CompilerGenerated]
	private void set_LocationWiresView(List<LocationWiresView> value) { }

	[CompilerGenerated]
	private void set_MailboxViews(List<LocationMailboxView> value) { }

	[CompilerGenerated]
	private void set_MapFakeBuildingViews(List<MapFakeBuildingView> value) { }

	[CompilerGenerated]
	public void set_MapMeshView(MapMeshView value) { }

	[CompilerGenerated]
	private void set_ParticleEffects(List<ParticleEffectView> value) { }

	[CompilerGenerated]
	public void set_PersonalRepositoryView(PersonalRepositoryView value) { }

	[CompilerGenerated]
	private void set_PlotParticleEffects(List<LocationPlotParticleEffect> value) { }

	[CompilerGenerated]
	private void set_PointOfInterestEntityViews(List<PointOfInterestEntityView> value) { }

	[CompilerGenerated]
	private void set_PrisonSpitInteractionViews(List<DialogInteractionView> value) { }

	[CompilerGenerated]
	public void set_RandomStaticGeometryViews(List<RandomStaticGeometryView> value) { }

	[CompilerGenerated]
	public void set_RealtimeLightsController(RealtimeLightsController value) { }

	[CompilerGenerated]
	public void set_ReflectionProbesCullingController(ReflectionProbesCullingController value) { }

	[CompilerGenerated]
	public void set_RenderersCullingController(RenderersCullingController value) { }

	[CompilerGenerated]
	public void set_RenderersCullingViews(RenderersCullingDataView value) { }

	[CompilerGenerated]
	public void set_ScenePostProcessingVolume(Volume value) { }

	[CompilerGenerated]
	public void set_ShadowsCullingController(ShadowsCullingController value) { }

	[CompilerGenerated]
	public void set_ShadowsCullingDataView(ShadowsCullingDataView value) { }

	[CompilerGenerated]
	public void set_SkyController(SkyController value) { }

	[CompilerGenerated]
	public void set_SoftwareOcclusionCullingController(SoftwareOcclusionCullingController value) { }

	[CompilerGenerated]
	public void set_SoftwareOcclusionCullingDataView(SoftwareOcclusionCullingDataView value) { }

	[CompilerGenerated]
	public void set_TaxCashView(TaxCashView value) { }

	[CompilerGenerated]
	public void set_TaxPointView(TaxPointView value) { }

	[CompilerGenerated]
	private void set_TrafficLightSystems(List<TrafficLightSystem> value) { }

	[CompilerGenerated]
	public void set_WaterController(WaterController value) { }

}

