namespace Game.Battle;

public class BattleScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private KeyboardBattleScreenContent <KeyboardContent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private TouchBattleScreenContent <TouchContent>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private AssetReference _scene; //Field offset: 0x28
	[SerializeField]
	private AssetReference _tattooUnlockScene; //Field offset: 0x30
	[SerializeField]
	private AssetReference _volumeProfile; //Field offset: 0x38
	[SerializeField]
	private AssetReference _safeDoorDrillOverlayStatView; //Field offset: 0x40
	[SerializeField]
	private AssetReference _damageDirectionView; //Field offset: 0x48
	[SerializeField]
	private AssetReference _noScaleUiView; //Field offset: 0x50
	[SerializeField]
	private AssetReference _markerView; //Field offset: 0x58
	[SerializeField]
	private AssetReference _pingMarkerView; //Field offset: 0x60
	[SerializeField]
	private AssetReference _locationEventMarkerView; //Field offset: 0x68
	[SerializeField]
	private AssetReference _capturePointMarkerView; //Field offset: 0x70
	[SerializeField]
	private AssetReference _mapMarkerView; //Field offset: 0x78
	[SerializeField]
	private AssetReference _vehicleMapMarkerView; //Field offset: 0x80
	[SerializeField]
	private AssetReference _mapMarkerSelectionView; //Field offset: 0x88
	[SerializeField]
	private AssetReference _mapDistrictNameView; //Field offset: 0x90
	[SerializeField]
	private Bank _battleBank; //Field offset: 0x98
	[SerializeField]
	private Bank _battleLocalizedBank; //Field offset: 0xA0
	[SerializeField]
	private AssetReference _targetHintMarkerView; //Field offset: 0xA8
	[SerializeField]
	private AssetReference _screamMarkerView; //Field offset: 0xB0
	[SerializeField]
	private AssetReference _spectatorMarkerView; //Field offset: 0xB8
	[SerializeField]
	private AssetReference _grenadeMarkerView; //Field offset: 0xC0
	[SerializeField]
	private AssetReference _handcuffView; //Field offset: 0xC8
	[SerializeField]
	private AssetReference _iconMarker3DView; //Field offset: 0xD0
	[SerializeField]
	private AssetReference _iconBlockRaidMarker3DView; //Field offset: 0xD8
	[SerializeField]
	private AssetReference _textWithIconMarker3DView; //Field offset: 0xE0
	[SerializeField]
	private AssetReference _vehicleMarker3DView; //Field offset: 0xE8
	[SerializeField]
	private AssetReference _timerMarker3DView; //Field offset: 0xF0
	[SerializeField]
	private AssetReference _breachMarker3DView; //Field offset: 0xF8
	[SerializeField]
	private AssetReference _cargoWorkbenchMarker3DView; //Field offset: 0x100
	[SerializeField]
	private AssetReference _radarShowingCopCarsView; //Field offset: 0x108
	[SerializeField]
	private AssetReference _inventorySelectedView; //Field offset: 0x110
	[SerializeField]
	private AssetReference _audioListener; //Field offset: 0x118
	[SerializeField]
	private AssetReference _compassPartyMarkerView; //Field offset: 0x120
	[SerializeField]
	private AssetReference _compassAlarmMarkerView; //Field offset: 0x128
	[SerializeField]
	private AssetReference _clanBattleWall; //Field offset: 0x130
	[SerializeField]
	private AssetReference _flagBattleZoneWall; //Field offset: 0x138
	[SerializeField]
	private AssetReference _exitBattleTimerView; //Field offset: 0x140
	[SerializeField]
	private AssetReference _plotUnlockBuilderView; //Field offset: 0x148
	[SerializeField]
	private AssetReference _movementServerAnimations; //Field offset: 0x150
	[SerializeField]
	private AssetReference _emotionServerAnimations; //Field offset: 0x158
	[SerializeField]
	private AssetReference _presentationDialogView; //Field offset: 0x160
	[SerializeField]
	private AssetReference _glassBreaker; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private BarterTraderViewDescriptions <BarterTraderViewDescriptions>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private CharacterLaundererViewDescription <CharacterLaundererViewDescription>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private PoliceBadgeViewDescriptions <PoliceBadgeViewDescriptions>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private BattleAssistanceViewDescription <BattleAssistanceViewDescription>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[SerializeField]
	private BattleStaminaViewDescription <BattleStaminaViewDescription>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private LocationViewDescriptions <LocationViewDescriptions>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private WeaponViewDescriptions <WeaponViewDescriptions>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private BattleWeaponSkinViewDescriptions <BattleWeaponSkinViewDescriptions>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private WeaponSkinViewDescriptions <WeaponSkinViewDescriptions>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[SerializeField]
	private UsableItemViewDescriptions <UsableItemViewDescriptions>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[SerializeField]
	private ThrowableItemViewDescriptions <ThrowableItemViewDescriptions>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[SerializeField]
	private CarUpgradeItemsViewDescription <CarUpgradeItemsViewDescription>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	private CarUpgradeSlotsViewDescription <CarUpgradeSlotsViewDescription>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[SerializeField]
	private EquipSlotViewDescriptions <EquipSlotViewDescriptions>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	private ExitZoneViewDescriptions <ExitZoneViewDescriptions>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[SerializeField]
	private ContainersViewDescriptions <ContainersViewDescriptions>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	[SerializeField]
	private SecurityPanelViewDescriptions <SecurityPanelViewDescriptions>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	[SerializeField]
	private MarkerViewDescriptions <MarkerViewDescriptions>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	[SerializeField]
	private Marker3DViewDescriptions <Marker3DViewDescriptions>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	[SerializeField]
	private MarkerFadeByTimerViewDescription <MarkerFadeByTimerViewDescription>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	[SerializeField]
	private DoorViewDescriptions <DoorViewDescriptions>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	[SerializeField]
	private LootViewDescriptions <LootViewDescriptions>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	[SerializeField]
	private CarViewDescriptions <CarViewDescriptions>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	[SerializeField]
	private CarSkinViewDescriptions <CarSkinViewDescriptions>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	[SerializeField]
	private CargoExchangerViewDescriptions <CargoExchangerViewDescriptions>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	[SerializeField]
	private HelicopterViewDescriptions <HelicopterViewDescriptions>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	[SerializeField]
	private HelicopterSkinViewDescriptions <HelicopterSkinViewDescriptions>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	[SerializeField]
	private LootObjectViewDescriptions <LootObjectViewDescriptions>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	[SerializeField]
	private CumulativeChargerViewDescriptions <CumulativeChargerViewDescriptions>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	[SerializeField]
	private BreakableColliderViewDescriptions <BreakableColliderViewDescriptions>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	[SerializeField]
	private BreakableColliderHitTypeViewDescriptions <BreakableColliderHitTypeViewDescriptions>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	[SerializeField]
	private MapMarkerViewDescriptions <MapMarkerViewDescriptions>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	[SerializeField]
	private CustomizerViewDescription <CustomizerViewDescription>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	[SerializeField]
	private CharacterSexesViewDescription <SexesViewDescription>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	[SerializeField]
	private HideObjectViewDescriptions <HideObjectViewDescriptions>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	[SerializeField]
	private ParticleEffectViewDescriptions <ParticleEffectViewDescriptions>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	[SerializeField]
	private LootNodeViewDescriptions <LootNodeViewDescriptions>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	[SerializeField]
	private CameraViewDescriptions <CameraViewDescriptions>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	[SerializeField]
	private NpcViewDescriptions <NpcViewDescriptions>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	[SerializeField]
	private TalkViewDescriptions <TalkViewDescriptions>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	[SerializeField]
	private PlayerCameraViewDescriptions <PlayerCameraViewDescriptions>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	[SerializeField]
	private CopSurrenderViewDescription <CopSurrenderViewDescription>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	[SerializeField]
	private BattleUISoundsViewDescription <SoundsDescription>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	[SerializeField]
	private UISoundEnumViewDescriptions <UISoundEnumViewDescriptions>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	[SerializeField]
	private CharacterRoleViewDescriptions <CharacterRoleViewDescriptions>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	[SerializeField]
	private PlayerSurrenderArrestViewDescription <PlayerSurrenderArrestViewDescription>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	[SerializeField]
	private DeathReasonViewDescriptions <DeathReasonViewDescriptions>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	[SerializeField]
	private BattleCharacterViewDescription <BattleCharacterViewDescription>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	[SerializeField]
	private LocalizationKeys <LocalizationKeys>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	[SerializeField]
	private LocationSurfaceTypeViewDescriptions <SurfaceTypeViewDescriptions>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	[SerializeField]
	private TargetPriorityViewDescription <TargetPriorityViewDescription>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	[SerializeField]
	private PlayerStateViewDescriptions <PlayerStateViewDescriptions>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	[SerializeField]
	private CargoViewDescriptions <CargoViewDescriptions>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	[SerializeField]
	private EmotionViewDescriptions <EmotionViewDescriptions>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	[SerializeField]
	private PlayerContextMenuViewDescriptions <PlayerContextMenuViewDescriptions>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	[SerializeField]
	private SafeDoorViewDescription <SafeDoorViewDescription>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	[SerializeField]
	private ParticleRecyclerDescription <LocationHitParticleRecyclerDescription>k__BackingField; //Field offset: 0x330
	[CompilerGenerated]
	[SerializeField]
	private PrototypesSettingsViewDescriptions <KeyboardMousePrototypesSettingsViewDescriptions>k__BackingField; //Field offset: 0x338
	[CompilerGenerated]
	[SerializeField]
	private PrototypesSettingsViewDescriptions <TouchPrototypesSettingsViewDescriptions>k__BackingField; //Field offset: 0x340
	[CompilerGenerated]
	[SerializeField]
	private WaterQuadTreeQualitySettings <KeyboardMouseWaterQualitySettings>k__BackingField; //Field offset: 0x348
	[CompilerGenerated]
	[SerializeField]
	private WaterQuadTreeQualitySettings <TouchWaterQualitySettings>k__BackingField; //Field offset: 0x350
	[CompilerGenerated]
	[SerializeField]
	private FurnitureLootViewDescription <FurnitureLootViewDescription>k__BackingField; //Field offset: 0x358
	[CompilerGenerated]
	[SerializeField]
	private BuildingLootViewDescription <BuildingLootViewDescription>k__BackingField; //Field offset: 0x360
	[CompilerGenerated]
	[SerializeField]
	private ColorPartyViewDescription <ColorPartyViewDescription>k__BackingField; //Field offset: 0x368
	[CompilerGenerated]
	[SerializeField]
	private TargetHintViewDescriptions <TargetHintViewDescriptions>k__BackingField; //Field offset: 0x370
	[CompilerGenerated]
	[SerializeField]
	private SoftwareOcclusionCullingSettings <KeyboardMouseSoftwareOcclusionCullingSettings>k__BackingField; //Field offset: 0x378
	[CompilerGenerated]
	[SerializeField]
	private SoftwareOcclusionCullingSettings <TouchSoftwareOcclusionCullingSettings>k__BackingField; //Field offset: 0x380
	[CompilerGenerated]
	[SerializeField]
	private CollectionTableViewDescriptions <CollectionTableViewDescriptions>k__BackingField; //Field offset: 0x388
	[CompilerGenerated]
	[SerializeField]
	private CargoOpenWorkbenchViewDescriptions <CargoOpenWorkbenchViewDescriptions>k__BackingField; //Field offset: 0x390
	[CompilerGenerated]
	[SerializeField]
	private CargoExchangeWorkbenchViewDescriptions <CargoExchangeWorkbenchViewDescriptions>k__BackingField; //Field offset: 0x398
	[CompilerGenerated]
	[SerializeField]
	private CargoProductionWorkbenchViewDescriptions <CargoProductionWorkbenchViewDescriptions>k__BackingField; //Field offset: 0x3A0
	[CompilerGenerated]
	[SerializeField]
	private CargoChargeWorkbenchViewDescriptions <CargoChargeWorkbenchViewDescriptions>k__BackingField; //Field offset: 0x3A8
	[CompilerGenerated]
	[SerializeField]
	private CargoWorkbenchTypeViewDescriptions <CargoWorkbenchTypeViewDescriptions>k__BackingField; //Field offset: 0x3B0
	[CompilerGenerated]
	[SerializeField]
	private VehicleLootViewDescriptions <VehicleLootViewDescriptions>k__BackingField; //Field offset: 0x3B8
	[CompilerGenerated]
	[SerializeField]
	private StorageBoxViewDescriptions <StorageBoxViewDescriptions>k__BackingField; //Field offset: 0x3C0
	[CompilerGenerated]
	[SerializeField]
	private PlotContainerViewDescriptions <PlotContainerViewDescriptions>k__BackingField; //Field offset: 0x3C8
	[CompilerGenerated]
	[SerializeField]
	private TrafficLightViewDescriptions <TrafficLightViewDescriptions>k__BackingField; //Field offset: 0x3D0
	[CompilerGenerated]
	[SerializeField]
	private ShelvingViewDescriptions <ShelvingViewDescriptions>k__BackingField; //Field offset: 0x3D8
	[CompilerGenerated]
	[SerializeField]
	private MoneyWorkbenchViewDescription <MoneyWorkbenchViewDescription>k__BackingField; //Field offset: 0x3E0
	[CompilerGenerated]
	[SerializeField]
	private MapBuildingDescription <PlayerPlotMapViewDescription>k__BackingField; //Field offset: 0x3E8
	[CompilerGenerated]
	[SerializeField]
	private MapBuildingDescription <CharacterPlotMapViewDescription>k__BackingField; //Field offset: 0x3F0
	[CompilerGenerated]
	[SerializeField]
	private MapBuildingDescription <MovePlotMapViewDescription>k__BackingField; //Field offset: 0x3F8
	[CompilerGenerated]
	[SerializeField]
	private CargoSellerViewDescription <CargoSellerViewDescription>k__BackingField; //Field offset: 0x400
	[CompilerGenerated]
	[SerializeField]
	private MapViewDescription <MapViewDescription>k__BackingField; //Field offset: 0x408
	[CompilerGenerated]
	[SerializeField]
	private VehiclesCollisionPointsViewDescription <VehiclesCollisionPointsViewDescription>k__BackingField; //Field offset: 0x410
	[CompilerGenerated]
	[SerializeField]
	private PlotSchemeViewDescriptions <PlotSchemeViewDescriptions>k__BackingField; //Field offset: 0x418
	[CompilerGenerated]
	[SerializeField]
	private RadioStationViewDescriptions <RadioStationViewDescriptions>k__BackingField; //Field offset: 0x420
	[CompilerGenerated]
	[SerializeField]
	private GrenadeViewDescriptions <GrenadeViewDescriptions>k__BackingField; //Field offset: 0x428
	[CompilerGenerated]
	[SerializeField]
	private ResourceNotificationViewDescription <KeyboardResourceNotificationViewDescription>k__BackingField; //Field offset: 0x430
	[CompilerGenerated]
	[SerializeField]
	private ResourceNotificationViewDescription <TouchResourceNotificationViewDescription>k__BackingField; //Field offset: 0x438
	[CompilerGenerated]
	[SerializeField]
	private ClanConquestObjectTypeViewDescriptions <ClanConquestObjectTypeViewDescriptions>k__BackingField; //Field offset: 0x440
	[CompilerGenerated]
	[SerializeField]
	private ClanBattleCompetitorsTeamsSizeViewDescriptions <ClanBattleCompetitorsTeamsSizeViewDescriptions>k__BackingField; //Field offset: 0x448
	[CompilerGenerated]
	[SerializeField]
	private SpineAdaptationViewDescription <SpineAdaptationViewDescription>k__BackingField; //Field offset: 0x450
	[CompilerGenerated]
	[SerializeField]
	private BlindedEffectViewDescriptions <BlindedEffectViewDescriptions>k__BackingField; //Field offset: 0x458
	[CompilerGenerated]
	[SerializeField]
	private ClanBattleViewDescription <ClanBattleViewDescription>k__BackingField; //Field offset: 0x460
	[CompilerGenerated]
	[SerializeField]
	private LaptopViewDescriptions <LaptopViewDescriptions>k__BackingField; //Field offset: 0x468
	[CompilerGenerated]
	[SerializeField]
	private LocationEventsViewDescription <LocationEventsViewDescription>k__BackingField; //Field offset: 0x470
	[CompilerGenerated]
	[SerializeField]
	private VehicleSeatTypeViewDescriptions <VehicleSeatTypeViewDescriptions>k__BackingField; //Field offset: 0x478
	[CompilerGenerated]
	[SerializeField]
	private UseHintViewDescription <UseHintViewDescription>k__BackingField; //Field offset: 0x480
	[CompilerGenerated]
	[SerializeField]
	private SettlementBuildingViewDescriptions <SettlementBuildingViewDescriptions>k__BackingField; //Field offset: 0x488
	[CompilerGenerated]
	[SerializeField]
	private PlotMainBuildingViewDescriptions <PlotMainBuildingViewDescriptions>k__BackingField; //Field offset: 0x490
	[CompilerGenerated]
	[SerializeField]
	private PlotCompoundWallViewDescriptions <PlotCompoundWallViewDescriptions>k__BackingField; //Field offset: 0x498
	[CompilerGenerated]
	[SerializeField]
	private PlotOutbuildingViewDescriptions <PlotOutbuildingViewDescriptions>k__BackingField; //Field offset: 0x4A0
	[CompilerGenerated]
	[SerializeField]
	private BuilderGroupEnumViewDescriptions <BuilderGroupEnumViewDescriptions>k__BackingField; //Field offset: 0x4A8
	[CompilerGenerated]
	[SerializeField]
	private CollectionTableUpgradeSlotViewDescriptions <CollectionTableUpgradeSlotViewDescriptions>k__BackingField; //Field offset: 0x4B0
	[CompilerGenerated]
	[SerializeField]
	private PopUpPresentationViewDescription <PopUpPresentationViewDescription>k__BackingField; //Field offset: 0x4B8
	[CompilerGenerated]
	[SerializeField]
	private DefenseBlockViewDescriptions <DefenseBlockViewDescriptions>k__BackingField; //Field offset: 0x4C0
	[CompilerGenerated]
	[SerializeField]
	private KillLogsViewDescription <KillLogsViewDescription>k__BackingField; //Field offset: 0x4C8
	[CompilerGenerated]
	[SerializeField]
	private FirstAidCabinetViewDescriptions <FirstAidCabinetViewDescriptions>k__BackingField; //Field offset: 0x4D0
	[CompilerGenerated]
	[SerializeField]
	private EquipSlotSoundsViewDescriptions <EquipSlotSoundsViewDescriptions>k__BackingField; //Field offset: 0x4D8
	[CompilerGenerated]
	[SerializeField]
	private SoundMarkerViewDescriptions <SoundMarkerViewDescriptions>k__BackingField; //Field offset: 0x4E0
	[CompilerGenerated]
	[SerializeField]
	private CopPresetViewDescriptions <CopPresetViewDescriptions>k__BackingField; //Field offset: 0x4E8
	[CompilerGenerated]
	[SerializeField]
	private VendorTreeNodeViewDescriptionsVersions <VendorTreeNodeViewDescriptionsVersions>k__BackingField; //Field offset: 0x4F0
	[CompilerGenerated]
	[SerializeField]
	private VendorTreeCustomNodeEnumViewDescriptions <VendorTreeCustomNodeEnumViewDescriptions>k__BackingField; //Field offset: 0x4F8
	[CompilerGenerated]
	[SerializeField]
	private GrandHeistViewDescriptions <GrandHeistViewDescriptions>k__BackingField; //Field offset: 0x500
	[CompilerGenerated]
	[SerializeField]
	private CodexTriggersViewDescriptions <CodexTriggersViewDescriptions>k__BackingField; //Field offset: 0x508
	[CompilerGenerated]
	[SerializeField]
	private RouletteViewDescriptions <RouletteViewDescriptions>k__BackingField; //Field offset: 0x510
	[CompilerGenerated]
	[SerializeField]
	private RouletteWheelSoundEnumViewDescriptions <RouletteWheelSoundEnumViewDescriptions>k__BackingField; //Field offset: 0x518
	[CompilerGenerated]
	[SerializeField]
	private DetentionPointsActionTypeViewDescriptions <DetentionPointsActionTypeViewDescriptions>k__BackingField; //Field offset: 0x520
	[CompilerGenerated]
	[SerializeField]
	private RouletteChipViewDescriptions <RouletteChipViewDescriptions>k__BackingField; //Field offset: 0x528
	[CompilerGenerated]
	[SerializeField]
	private CashWithdrawalViewDescriptions <CashWithdrawalViewDescriptions>k__BackingField; //Field offset: 0x530
	[CompilerGenerated]
	[SerializeField]
	private PointOfInterestViewDescriptions <PointOfInterestViewDescriptions>k__BackingField; //Field offset: 0x538
	[CompilerGenerated]
	[SerializeField]
	private InventoryRevealViewDescriptions <RevealViewDescriptions>k__BackingField; //Field offset: 0x540
	[CompilerGenerated]
	[SerializeField]
	private AccessEntitySoundEnumViewDescriptions <AccessEntitySoundEnumViewDescriptions>k__BackingField; //Field offset: 0x548
	[CompilerGenerated]
	[SerializeField]
	private AccessEntityViewDescriptions <AccessEntityViewDescriptions>k__BackingField; //Field offset: 0x550
	[CompilerGenerated]
	[SerializeField]
	private BattleCharacterSexSoundEnumViewDescriptions <CharacterSexSoundEnumViewDescriptions>k__BackingField; //Field offset: 0x558
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private SpriteAtlasContent <PlanningBoardSpriteAtlasGroup>k__BackingField; //Field offset: 0x560
	[CompilerGenerated]
	[SerializeField]
	private SpriteAtlasContent <EmotionSpriteAtlasGroup>k__BackingField; //Field offset: 0x568
	[CompilerGenerated]
	[SerializeField]
	private SpriteAtlasContent <TattooSpriteAtlasGroup>k__BackingField; //Field offset: 0x570
	[CompilerGenerated]
	private SceneContent<BattleScreenView> <Scene>k__BackingField; //Field offset: 0x578
	[CompilerGenerated]
	private SceneContent<TattooUnlockSceneView> <TattooUnlockScene>k__BackingField; //Field offset: 0x580
	[CompilerGenerated]
	private NotInstantiateLoadedContent<VolumeProfile> <VolumeProfile>k__BackingField; //Field offset: 0x588
	[CompilerGenerated]
	private PooledLoadedComponentContent<ProgressMarkerView> <ProgressMarkerView>k__BackingField; //Field offset: 0x590
	[CompilerGenerated]
	private PooledLoadedComponentContent<DamageDirectionView> <IncomingDamageNotificationView>k__BackingField; //Field offset: 0x598
	[CompilerGenerated]
	private LoadedComponentContent<BattleUiNoScaleView> <NoScaleUiView>k__BackingField; //Field offset: 0x5A0
	[CompilerGenerated]
	private LoadedComponentContent<MarkerView> <MarkerView>k__BackingField; //Field offset: 0x5A8
	[CompilerGenerated]
	private PooledLoadedComponentContent<PingMarkerView> <PingMarkerView>k__BackingField; //Field offset: 0x5B0
	[CompilerGenerated]
	private PooledLoadedComponentContent<CapturePointMarkerView> <CapturePointMarkerView>k__BackingField; //Field offset: 0x5B8
	[CompilerGenerated]
	private SoundBankContent <BattleBankContent>k__BackingField; //Field offset: 0x5C0
	[CompilerGenerated]
	private SoundBankContent <BattleLocalizedBankContent>k__BackingField; //Field offset: 0x5C8
	[CompilerGenerated]
	private PooledLoadedComponentContent<MapMarkerView> <MapMarkerView>k__BackingField; //Field offset: 0x5D0
	[CompilerGenerated]
	private PooledLoadedComponentContent<LocationEventMapMarkerView> <LocationEventMarkerView>k__BackingField; //Field offset: 0x5D8
	[CompilerGenerated]
	private PooledLoadedComponentContent<VehicleMapMarkerView> <VehicleMapMarkerView>k__BackingField; //Field offset: 0x5E0
	[CompilerGenerated]
	private CachedLoadedComponentContent<MapMarkerSelectionView> <MapMarkerSelectionView>k__BackingField; //Field offset: 0x5E8
	[CompilerGenerated]
	private PooledLoadedComponentContent<MapDistrictNameView> <MapDistrictNameView>k__BackingField; //Field offset: 0x5F0
	[CompilerGenerated]
	private PooledLoadedComponentContent<TargetHintMarkerView> <TargetHintMarkerView>k__BackingField; //Field offset: 0x5F8
	[CompilerGenerated]
	private PooledLoadedComponentContent<ScreamMarkerView> <ScreamMarkerView>k__BackingField; //Field offset: 0x600
	[CompilerGenerated]
	private PooledLoadedComponentContent<SpectatorMarkerView> <SpectatorMarkerView>k__BackingField; //Field offset: 0x608
	[CompilerGenerated]
	private PooledLoadedComponentContent<GrenadeMarkerView> <GrenadeMarkerView>k__BackingField; //Field offset: 0x610
	[CompilerGenerated]
	private PooledLoadedComponentContent<HandcuffView> <HandcuffView>k__BackingField; //Field offset: 0x618
	[CompilerGenerated]
	private PooledLoadedComponentContent<IconMarker3DView> <IconMarker3DView>k__BackingField; //Field offset: 0x620
	[CompilerGenerated]
	private PooledLoadedComponentContent<IconBlockRaidMarker3DView> <IconBlockRaidMarker3DView>k__BackingField; //Field offset: 0x628
	[CompilerGenerated]
	private PooledLoadedComponentContent<IconWithTextMarker3DView> <TextForIconMarker3DView>k__BackingField; //Field offset: 0x630
	[CompilerGenerated]
	private PooledLoadedComponentContent<VehicleMarker3DView> <VehicleMarker3DView>k__BackingField; //Field offset: 0x638
	[CompilerGenerated]
	private PooledLoadedComponentContent<TimerMarker3DView> <TimerMarker3DView>k__BackingField; //Field offset: 0x640
	[CompilerGenerated]
	private PooledLoadedComponentContent<BreachMarker3DView> <BreachMarker3DView>k__BackingField; //Field offset: 0x648
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoWorkbenchMarker3DView> <CargoWorkbenchMarker3DView>k__BackingField; //Field offset: 0x650
	[CompilerGenerated]
	private CachedLoadedComponentContent<RadarShowingCopCarsView> <RadarShowingCopCarsView>k__BackingField; //Field offset: 0x658
	[CompilerGenerated]
	private PooledLoadedComponentContent<InventorySelectedView> <InventorySelectedView>k__BackingField; //Field offset: 0x660
	[CompilerGenerated]
	private LoadedComponentContent<AudioListenerView> <AudioListener>k__BackingField; //Field offset: 0x668
	[CompilerGenerated]
	private PooledLoadedComponentContent<CompassMarkerView> <CompassPartyMarkerView>k__BackingField; //Field offset: 0x670
	[CompilerGenerated]
	private PooledLoadedComponentContent<CompassMarkerView> <CompassAlarmMarkerView>k__BackingField; //Field offset: 0x678
	[CompilerGenerated]
	private PooledLoadedComponentContent<Transform> <ClanBattleWall>k__BackingField; //Field offset: 0x680
	[CompilerGenerated]
	private PooledLoadedComponentContent<Transform> <FlagBattleZoneWall>k__BackingField; //Field offset: 0x688
	[CompilerGenerated]
	private CachedLoadedComponentContent<DeferredAlarmView> <ExitBattleTimerView>k__BackingField; //Field offset: 0x690
	[CompilerGenerated]
	private PooledLoadedComponentContent<PlotUnlockBuilderView> <PlotUnlockBuilderView>k__BackingField; //Field offset: 0x698
	[CompilerGenerated]
	private NotInstantiateLoadedContent<TextAsset> <MovementServerAnimations>k__BackingField; //Field offset: 0x6A0
	[CompilerGenerated]
	private NotInstantiateLoadedContent<TextAsset> <EmotionServerAnimations>k__BackingField; //Field offset: 0x6A8
	[CompilerGenerated]
	private CachedLoadedComponentContent<PopUpPresentationDialogView> <PresentationDialogView>k__BackingField; //Field offset: 0x6B0
	[CompilerGenerated]
	private PooledLoadedComponentContent<Transform> <GlassBreakerView>k__BackingField; //Field offset: 0x6B8

	public private AccessEntitySoundEnumViewDescriptions AccessEntitySoundEnumViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AccessEntityViewDescriptions AccessEntityViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<AudioListenerView> AudioListener
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BarterTraderViewDescriptions BarterTraderViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattleAssistanceViewDescription BattleAssistanceViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SoundBankContent BattleBankContent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattleCharacterViewDescription BattleCharacterViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SoundBankContent BattleLocalizedBankContent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattleStaminaViewDescription BattleStaminaViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattleWeaponSkinViewDescriptions BattleWeaponSkinViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BlindedEffectViewDescriptions BlindedEffectViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<BreachMarker3DView> BreachMarker3DView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BreakableColliderHitTypeViewDescriptions BreakableColliderHitTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BreakableColliderViewDescriptions BreakableColliderViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BuilderGroupEnumViewDescriptions BuilderGroupEnumViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BuildingLootViewDescription BuildingLootViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CameraViewDescriptions CameraViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CapturePointMarkerView> CapturePointMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CargoChargeWorkbenchViewDescriptions CargoChargeWorkbenchViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CargoExchangerViewDescriptions CargoExchangerViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CargoExchangeWorkbenchViewDescriptions CargoExchangeWorkbenchViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CargoOpenWorkbenchViewDescriptions CargoOpenWorkbenchViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CargoProductionWorkbenchViewDescriptions CargoProductionWorkbenchViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CargoSellerViewDescription CargoSellerViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CargoViewDescriptions CargoViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CargoWorkbenchMarker3DView> CargoWorkbenchMarker3DView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CargoWorkbenchTypeViewDescriptions CargoWorkbenchTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarSkinViewDescriptions CarSkinViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarUpgradeItemsViewDescription CarUpgradeItemsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarUpgradeSlotsViewDescription CarUpgradeSlotsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarViewDescriptions CarViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CashWithdrawalViewDescriptions CashWithdrawalViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterLaundererViewDescription CharacterLaundererViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MapBuildingDescription CharacterPlotMapViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterRoleViewDescriptions CharacterRoleViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattleCharacterSexSoundEnumViewDescriptions CharacterSexSoundEnumViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanBattleCompetitorsTeamsSizeViewDescriptions ClanBattleCompetitorsTeamsSizeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanBattleViewDescription ClanBattleViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<Transform> ClanBattleWall
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanConquestObjectTypeViewDescriptions ClanConquestObjectTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CodexTriggersViewDescriptions CodexTriggersViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CollectionTableUpgradeSlotViewDescriptions CollectionTableUpgradeSlotViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CollectionTableViewDescriptions CollectionTableViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ColorPartyViewDescription ColorPartyViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CompassMarkerView> CompassAlarmMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<CompassMarkerView> CompassPartyMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ContainersViewDescriptions ContainersViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CopPresetViewDescriptions CopPresetViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CopSurrenderViewDescription CopSurrenderViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CumulativeChargerViewDescriptions CumulativeChargerViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CustomizerViewDescription CustomizerViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DeathReasonViewDescriptions DeathReasonViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DefenseBlockViewDescriptions DefenseBlockViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DetentionPointsActionTypeViewDescriptions DetentionPointsActionTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DoorViewDescriptions DoorViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private NotInstantiateLoadedContent<TextAsset> EmotionServerAnimations
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpriteAtlasContent EmotionSpriteAtlasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EmotionViewDescriptions EmotionViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EquipSlotSoundsViewDescriptions EquipSlotSoundsViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EquipSlotViewDescriptions EquipSlotViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<DeferredAlarmView> ExitBattleTimerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ExitZoneViewDescriptions ExitZoneViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private FirstAidCabinetViewDescriptions FirstAidCabinetViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<Transform> FlagBattleZoneWall
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private FurnitureLootViewDescription FurnitureLootViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<Transform> GlassBreakerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GrandHeistViewDescriptions GrandHeistViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<GrenadeMarkerView> GrenadeMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GrenadeViewDescriptions GrenadeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<HandcuffView> HandcuffView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private HelicopterSkinViewDescriptions HelicopterSkinViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private HelicopterViewDescriptions HelicopterViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private HideObjectViewDescriptions HideObjectViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<IconBlockRaidMarker3DView> IconBlockRaidMarker3DView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<IconMarker3DView> IconMarker3DView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<DamageDirectionView> IncomingDamageNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<InventorySelectedView> InventorySelectedView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private KeyboardBattleScreenContent KeyboardContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrototypesSettingsViewDescriptions KeyboardMousePrototypesSettingsViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SoftwareOcclusionCullingSettings KeyboardMouseSoftwareOcclusionCullingSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private WaterQuadTreeQualitySettings KeyboardMouseWaterQualitySettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ResourceNotificationViewDescription KeyboardResourceNotificationViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private KillLogsViewDescription KillLogsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LaptopViewDescriptions LaptopViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizationKeys LocalizationKeys
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<LocationEventMapMarkerView> LocationEventMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocationEventsViewDescription LocationEventsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ParticleRecyclerDescription LocationHitParticleRecyclerDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocationViewDescriptions LocationViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LootNodeViewDescriptions LootNodeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LootObjectViewDescriptions LootObjectViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LootViewDescriptions LootViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MapDistrictNameView> MapDistrictNameView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<MapMarkerSelectionView> MapMarkerSelectionView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<MapMarkerView> MapMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MapMarkerViewDescriptions MapMarkerViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MapViewDescription MapViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Marker3DViewDescriptions Marker3DViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MarkerFadeByTimerViewDescription MarkerFadeByTimerViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<MarkerView> MarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MarkerViewDescriptions MarkerViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MoneyWorkbenchViewDescription MoneyWorkbenchViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private NotInstantiateLoadedContent<TextAsset> MovementServerAnimations
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MapBuildingDescription MovePlotMapViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<BattleUiNoScaleView> NoScaleUiView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private NpcViewDescriptions NpcViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ParticleEffectViewDescriptions ParticleEffectViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PingMarkerView> PingMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpriteAtlasContent PlanningBoardSpriteAtlasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlayerCameraViewDescriptions PlayerCameraViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlayerContextMenuViewDescriptions PlayerContextMenuViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MapBuildingDescription PlayerPlotMapViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlayerStateViewDescriptions PlayerStateViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlayerSurrenderArrestViewDescription PlayerSurrenderArrestViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlotCompoundWallViewDescriptions PlotCompoundWallViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlotContainerViewDescriptions PlotContainerViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlotMainBuildingViewDescriptions PlotMainBuildingViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlotOutbuildingViewDescriptions PlotOutbuildingViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlotSchemeViewDescriptions PlotSchemeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<PlotUnlockBuilderView> PlotUnlockBuilderView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PointOfInterestViewDescriptions PointOfInterestViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PoliceBadgeViewDescriptions PoliceBadgeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PopUpPresentationViewDescription PopUpPresentationViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<PopUpPresentationDialogView> PresentationDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ProgressMarkerView> ProgressMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<RadarShowingCopCarsView> RadarShowingCopCarsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RadioStationViewDescriptions RadioStationViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InventoryRevealViewDescriptions RevealViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RouletteChipViewDescriptions RouletteChipViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RouletteViewDescriptions RouletteViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RouletteWheelSoundEnumViewDescriptions RouletteWheelSoundEnumViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SafeDoorViewDescription SafeDoorViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SceneContent<BattleScreenView> Scene
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<ScreamMarkerView> ScreamMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SecurityPanelViewDescriptions SecurityPanelViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SettlementBuildingViewDescriptions SettlementBuildingViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterSexesViewDescription SexesViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ShelvingViewDescriptions ShelvingViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SoundMarkerViewDescriptions SoundMarkerViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattleUISoundsViewDescription SoundsDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<SpectatorMarkerView> SpectatorMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpineAdaptationViewDescription SpineAdaptationViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StorageBoxViewDescriptions StorageBoxViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocationSurfaceTypeViewDescriptions SurfaceTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TalkViewDescriptions TalkViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<TargetHintMarkerView> TargetHintMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TargetHintViewDescriptions TargetHintViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TargetPriorityViewDescription TargetPriorityViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpriteAtlasContent TattooSpriteAtlasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SceneContent<TattooUnlockSceneView> TattooUnlockScene
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<IconWithTextMarker3DView> TextForIconMarker3DView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ThrowableItemViewDescriptions ThrowableItemViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<TimerMarker3DView> TimerMarker3DView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TouchBattleScreenContent TouchContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrototypesSettingsViewDescriptions TouchPrototypesSettingsViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ResourceNotificationViewDescription TouchResourceNotificationViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SoftwareOcclusionCullingSettings TouchSoftwareOcclusionCullingSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private WaterQuadTreeQualitySettings TouchWaterQualitySettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TrafficLightViewDescriptions TrafficLightViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private UISoundEnumViewDescriptions UISoundEnumViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private UsableItemViewDescriptions UsableItemViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private UseHintViewDescription UseHintViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private VehicleLootViewDescriptions VehicleLootViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<VehicleMapMarkerView> VehicleMapMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<VehicleMarker3DView> VehicleMarker3DView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private VehiclesCollisionPointsViewDescription VehiclesCollisionPointsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private VehicleSeatTypeViewDescriptions VehicleSeatTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private VendorTreeCustomNodeEnumViewDescriptions VendorTreeCustomNodeEnumViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private VendorTreeNodeViewDescriptionsVersions VendorTreeNodeViewDescriptionsVersions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private NotInstantiateLoadedContent<VolumeProfile> VolumeProfile
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private WeaponSkinViewDescriptions WeaponSkinViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private WeaponViewDescriptions WeaponViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public BattleScreenContent() { }

	[CompilerGenerated]
	public AccessEntitySoundEnumViewDescriptions get_AccessEntitySoundEnumViewDescriptions() { }

	[CompilerGenerated]
	public AccessEntityViewDescriptions get_AccessEntityViewDescriptions() { }

	[CompilerGenerated]
	public LoadedComponentContent<AudioListenerView> get_AudioListener() { }

	[CompilerGenerated]
	public BarterTraderViewDescriptions get_BarterTraderViewDescriptions() { }

	[CompilerGenerated]
	public BattleAssistanceViewDescription get_BattleAssistanceViewDescription() { }

	[CompilerGenerated]
	public SoundBankContent get_BattleBankContent() { }

	[CompilerGenerated]
	public BattleCharacterViewDescription get_BattleCharacterViewDescription() { }

	[CompilerGenerated]
	public SoundBankContent get_BattleLocalizedBankContent() { }

	[CompilerGenerated]
	public BattleStaminaViewDescription get_BattleStaminaViewDescription() { }

	[CompilerGenerated]
	public BattleWeaponSkinViewDescriptions get_BattleWeaponSkinViewDescriptions() { }

	[CompilerGenerated]
	public BlindedEffectViewDescriptions get_BlindedEffectViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BreachMarker3DView> get_BreachMarker3DView() { }

	[CompilerGenerated]
	public BreakableColliderHitTypeViewDescriptions get_BreakableColliderHitTypeViewDescriptions() { }

	[CompilerGenerated]
	public BreakableColliderViewDescriptions get_BreakableColliderViewDescriptions() { }

	[CompilerGenerated]
	public BuilderGroupEnumViewDescriptions get_BuilderGroupEnumViewDescriptions() { }

	[CompilerGenerated]
	public BuildingLootViewDescription get_BuildingLootViewDescription() { }

	[CompilerGenerated]
	public CameraViewDescriptions get_CameraViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CapturePointMarkerView> get_CapturePointMarkerView() { }

	[CompilerGenerated]
	public CargoChargeWorkbenchViewDescriptions get_CargoChargeWorkbenchViewDescriptions() { }

	[CompilerGenerated]
	public CargoExchangerViewDescriptions get_CargoExchangerViewDescriptions() { }

	[CompilerGenerated]
	public CargoExchangeWorkbenchViewDescriptions get_CargoExchangeWorkbenchViewDescriptions() { }

	[CompilerGenerated]
	public CargoOpenWorkbenchViewDescriptions get_CargoOpenWorkbenchViewDescriptions() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchViewDescriptions get_CargoProductionWorkbenchViewDescriptions() { }

	[CompilerGenerated]
	public CargoSellerViewDescription get_CargoSellerViewDescription() { }

	[CompilerGenerated]
	public CargoViewDescriptions get_CargoViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoWorkbenchMarker3DView> get_CargoWorkbenchMarker3DView() { }

	[CompilerGenerated]
	public CargoWorkbenchTypeViewDescriptions get_CargoWorkbenchTypeViewDescriptions() { }

	[CompilerGenerated]
	public CarSkinViewDescriptions get_CarSkinViewDescriptions() { }

	[CompilerGenerated]
	public CarUpgradeItemsViewDescription get_CarUpgradeItemsViewDescription() { }

	[CompilerGenerated]
	public CarUpgradeSlotsViewDescription get_CarUpgradeSlotsViewDescription() { }

	[CompilerGenerated]
	public CarViewDescriptions get_CarViewDescriptions() { }

	[CompilerGenerated]
	public CashWithdrawalViewDescriptions get_CashWithdrawalViewDescriptions() { }

	[CompilerGenerated]
	public CharacterLaundererViewDescription get_CharacterLaundererViewDescription() { }

	[CompilerGenerated]
	public MapBuildingDescription get_CharacterPlotMapViewDescription() { }

	[CompilerGenerated]
	public CharacterRoleViewDescriptions get_CharacterRoleViewDescriptions() { }

	[CompilerGenerated]
	public BattleCharacterSexSoundEnumViewDescriptions get_CharacterSexSoundEnumViewDescriptions() { }

	[CompilerGenerated]
	public ClanBattleCompetitorsTeamsSizeViewDescriptions get_ClanBattleCompetitorsTeamsSizeViewDescriptions() { }

	[CompilerGenerated]
	public ClanBattleViewDescription get_ClanBattleViewDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<Transform> get_ClanBattleWall() { }

	[CompilerGenerated]
	public ClanConquestObjectTypeViewDescriptions get_ClanConquestObjectTypeViewDescriptions() { }

	[CompilerGenerated]
	public CodexTriggersViewDescriptions get_CodexTriggersViewDescriptions() { }

	[CompilerGenerated]
	public CollectionTableUpgradeSlotViewDescriptions get_CollectionTableUpgradeSlotViewDescriptions() { }

	[CompilerGenerated]
	public CollectionTableViewDescriptions get_CollectionTableViewDescriptions() { }

	[CompilerGenerated]
	public ColorPartyViewDescription get_ColorPartyViewDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CompassMarkerView> get_CompassAlarmMarkerView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CompassMarkerView> get_CompassPartyMarkerView() { }

	[CompilerGenerated]
	public ContainersViewDescriptions get_ContainersViewDescriptions() { }

	[CompilerGenerated]
	public CopPresetViewDescriptions get_CopPresetViewDescriptions() { }

	[CompilerGenerated]
	public CopSurrenderViewDescription get_CopSurrenderViewDescription() { }

	[CompilerGenerated]
	public CumulativeChargerViewDescriptions get_CumulativeChargerViewDescriptions() { }

	[CompilerGenerated]
	public CustomizerViewDescription get_CustomizerViewDescription() { }

	[CompilerGenerated]
	public DeathReasonViewDescriptions get_DeathReasonViewDescriptions() { }

	[CompilerGenerated]
	public DefenseBlockViewDescriptions get_DefenseBlockViewDescriptions() { }

	[CompilerGenerated]
	public DetentionPointsActionTypeViewDescriptions get_DetentionPointsActionTypeViewDescriptions() { }

	[CompilerGenerated]
	public DoorViewDescriptions get_DoorViewDescriptions() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<TextAsset> get_EmotionServerAnimations() { }

	[CompilerGenerated]
	public SpriteAtlasContent get_EmotionSpriteAtlasGroup() { }

	[CompilerGenerated]
	public EmotionViewDescriptions get_EmotionViewDescriptions() { }

	[CompilerGenerated]
	public EquipSlotSoundsViewDescriptions get_EquipSlotSoundsViewDescriptions() { }

	[CompilerGenerated]
	public EquipSlotViewDescriptions get_EquipSlotViewDescriptions() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<DeferredAlarmView> get_ExitBattleTimerView() { }

	[CompilerGenerated]
	public ExitZoneViewDescriptions get_ExitZoneViewDescriptions() { }

	[CompilerGenerated]
	public FirstAidCabinetViewDescriptions get_FirstAidCabinetViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<Transform> get_FlagBattleZoneWall() { }

	[CompilerGenerated]
	public FurnitureLootViewDescription get_FurnitureLootViewDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<Transform> get_GlassBreakerView() { }

	[CompilerGenerated]
	public GrandHeistViewDescriptions get_GrandHeistViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<GrenadeMarkerView> get_GrenadeMarkerView() { }

	[CompilerGenerated]
	public GrenadeViewDescriptions get_GrenadeViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<HandcuffView> get_HandcuffView() { }

	[CompilerGenerated]
	public HelicopterSkinViewDescriptions get_HelicopterSkinViewDescriptions() { }

	[CompilerGenerated]
	public HelicopterViewDescriptions get_HelicopterViewDescriptions() { }

	[CompilerGenerated]
	public HideObjectViewDescriptions get_HideObjectViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<IconBlockRaidMarker3DView> get_IconBlockRaidMarker3DView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<IconMarker3DView> get_IconMarker3DView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<DamageDirectionView> get_IncomingDamageNotificationView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<InventorySelectedView> get_InventorySelectedView() { }

	[CompilerGenerated]
	public KeyboardBattleScreenContent get_KeyboardContent() { }

	[CompilerGenerated]
	public PrototypesSettingsViewDescriptions get_KeyboardMousePrototypesSettingsViewDescriptions() { }

	[CompilerGenerated]
	public SoftwareOcclusionCullingSettings get_KeyboardMouseSoftwareOcclusionCullingSettings() { }

	[CompilerGenerated]
	public WaterQuadTreeQualitySettings get_KeyboardMouseWaterQualitySettings() { }

	[CompilerGenerated]
	public ResourceNotificationViewDescription get_KeyboardResourceNotificationViewDescription() { }

	[CompilerGenerated]
	public KillLogsViewDescription get_KillLogsViewDescription() { }

	[CompilerGenerated]
	public LaptopViewDescriptions get_LaptopViewDescriptions() { }

	[CompilerGenerated]
	public LocalizationKeys get_LocalizationKeys() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<LocationEventMapMarkerView> get_LocationEventMarkerView() { }

	[CompilerGenerated]
	public LocationEventsViewDescription get_LocationEventsViewDescription() { }

	[CompilerGenerated]
	public ParticleRecyclerDescription get_LocationHitParticleRecyclerDescription() { }

	[CompilerGenerated]
	public LocationViewDescriptions get_LocationViewDescriptions() { }

	[CompilerGenerated]
	public LootNodeViewDescriptions get_LootNodeViewDescriptions() { }

	[CompilerGenerated]
	public LootObjectViewDescriptions get_LootObjectViewDescriptions() { }

	[CompilerGenerated]
	public LootViewDescriptions get_LootViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MapDistrictNameView> get_MapDistrictNameView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<MapMarkerSelectionView> get_MapMarkerSelectionView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<MapMarkerView> get_MapMarkerView() { }

	[CompilerGenerated]
	public MapMarkerViewDescriptions get_MapMarkerViewDescriptions() { }

	[CompilerGenerated]
	public MapViewDescription get_MapViewDescription() { }

	[CompilerGenerated]
	public Marker3DViewDescriptions get_Marker3DViewDescriptions() { }

	[CompilerGenerated]
	public MarkerFadeByTimerViewDescription get_MarkerFadeByTimerViewDescription() { }

	[CompilerGenerated]
	public LoadedComponentContent<MarkerView> get_MarkerView() { }

	[CompilerGenerated]
	public MarkerViewDescriptions get_MarkerViewDescriptions() { }

	[CompilerGenerated]
	public MoneyWorkbenchViewDescription get_MoneyWorkbenchViewDescription() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<TextAsset> get_MovementServerAnimations() { }

	[CompilerGenerated]
	public MapBuildingDescription get_MovePlotMapViewDescription() { }

	[CompilerGenerated]
	public LoadedComponentContent<BattleUiNoScaleView> get_NoScaleUiView() { }

	[CompilerGenerated]
	public NpcViewDescriptions get_NpcViewDescriptions() { }

	[CompilerGenerated]
	public ParticleEffectViewDescriptions get_ParticleEffectViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PingMarkerView> get_PingMarkerView() { }

	[CompilerGenerated]
	public SpriteAtlasContent get_PlanningBoardSpriteAtlasGroup() { }

	[CompilerGenerated]
	public PlayerCameraViewDescriptions get_PlayerCameraViewDescriptions() { }

	[CompilerGenerated]
	public PlayerContextMenuViewDescriptions get_PlayerContextMenuViewDescriptions() { }

	[CompilerGenerated]
	public MapBuildingDescription get_PlayerPlotMapViewDescription() { }

	[CompilerGenerated]
	public PlayerStateViewDescriptions get_PlayerStateViewDescriptions() { }

	[CompilerGenerated]
	public PlayerSurrenderArrestViewDescription get_PlayerSurrenderArrestViewDescription() { }

	[CompilerGenerated]
	public PlotCompoundWallViewDescriptions get_PlotCompoundWallViewDescriptions() { }

	[CompilerGenerated]
	public PlotContainerViewDescriptions get_PlotContainerViewDescriptions() { }

	[CompilerGenerated]
	public PlotMainBuildingViewDescriptions get_PlotMainBuildingViewDescriptions() { }

	[CompilerGenerated]
	public PlotOutbuildingViewDescriptions get_PlotOutbuildingViewDescriptions() { }

	[CompilerGenerated]
	public PlotSchemeViewDescriptions get_PlotSchemeViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PlotUnlockBuilderView> get_PlotUnlockBuilderView() { }

	[CompilerGenerated]
	public PointOfInterestViewDescriptions get_PointOfInterestViewDescriptions() { }

	[CompilerGenerated]
	public PoliceBadgeViewDescriptions get_PoliceBadgeViewDescriptions() { }

	[CompilerGenerated]
	public PopUpPresentationViewDescription get_PopUpPresentationViewDescription() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<PopUpPresentationDialogView> get_PresentationDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ProgressMarkerView> get_ProgressMarkerView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<RadarShowingCopCarsView> get_RadarShowingCopCarsView() { }

	[CompilerGenerated]
	public RadioStationViewDescriptions get_RadioStationViewDescriptions() { }

	[CompilerGenerated]
	public InventoryRevealViewDescriptions get_RevealViewDescriptions() { }

	[CompilerGenerated]
	public RouletteChipViewDescriptions get_RouletteChipViewDescriptions() { }

	[CompilerGenerated]
	public RouletteViewDescriptions get_RouletteViewDescriptions() { }

	[CompilerGenerated]
	public RouletteWheelSoundEnumViewDescriptions get_RouletteWheelSoundEnumViewDescriptions() { }

	[CompilerGenerated]
	public SafeDoorViewDescription get_SafeDoorViewDescription() { }

	[CompilerGenerated]
	public SceneContent<BattleScreenView> get_Scene() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ScreamMarkerView> get_ScreamMarkerView() { }

	[CompilerGenerated]
	public SecurityPanelViewDescriptions get_SecurityPanelViewDescriptions() { }

	[CompilerGenerated]
	public SettlementBuildingViewDescriptions get_SettlementBuildingViewDescriptions() { }

	[CompilerGenerated]
	public CharacterSexesViewDescription get_SexesViewDescription() { }

	[CompilerGenerated]
	public ShelvingViewDescriptions get_ShelvingViewDescriptions() { }

	[CompilerGenerated]
	public SoundMarkerViewDescriptions get_SoundMarkerViewDescriptions() { }

	[CompilerGenerated]
	public BattleUISoundsViewDescription get_SoundsDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SpectatorMarkerView> get_SpectatorMarkerView() { }

	[CompilerGenerated]
	public SpineAdaptationViewDescription get_SpineAdaptationViewDescription() { }

	[CompilerGenerated]
	public StorageBoxViewDescriptions get_StorageBoxViewDescriptions() { }

	[CompilerGenerated]
	public LocationSurfaceTypeViewDescriptions get_SurfaceTypeViewDescriptions() { }

	[CompilerGenerated]
	public TalkViewDescriptions get_TalkViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<TargetHintMarkerView> get_TargetHintMarkerView() { }

	[CompilerGenerated]
	public TargetHintViewDescriptions get_TargetHintViewDescriptions() { }

	[CompilerGenerated]
	public TargetPriorityViewDescription get_TargetPriorityViewDescription() { }

	[CompilerGenerated]
	public SpriteAtlasContent get_TattooSpriteAtlasGroup() { }

	[CompilerGenerated]
	public SceneContent<TattooUnlockSceneView> get_TattooUnlockScene() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<IconWithTextMarker3DView> get_TextForIconMarker3DView() { }

	[CompilerGenerated]
	public ThrowableItemViewDescriptions get_ThrowableItemViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<TimerMarker3DView> get_TimerMarker3DView() { }

	[CompilerGenerated]
	public TouchBattleScreenContent get_TouchContent() { }

	[CompilerGenerated]
	public PrototypesSettingsViewDescriptions get_TouchPrototypesSettingsViewDescriptions() { }

	[CompilerGenerated]
	public ResourceNotificationViewDescription get_TouchResourceNotificationViewDescription() { }

	[CompilerGenerated]
	public SoftwareOcclusionCullingSettings get_TouchSoftwareOcclusionCullingSettings() { }

	[CompilerGenerated]
	public WaterQuadTreeQualitySettings get_TouchWaterQualitySettings() { }

	[CompilerGenerated]
	public TrafficLightViewDescriptions get_TrafficLightViewDescriptions() { }

	[CompilerGenerated]
	public UISoundEnumViewDescriptions get_UISoundEnumViewDescriptions() { }

	[CompilerGenerated]
	public UsableItemViewDescriptions get_UsableItemViewDescriptions() { }

	[CompilerGenerated]
	public UseHintViewDescription get_UseHintViewDescription() { }

	[CompilerGenerated]
	public VehicleLootViewDescriptions get_VehicleLootViewDescriptions() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<VehicleMapMarkerView> get_VehicleMapMarkerView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<VehicleMarker3DView> get_VehicleMarker3DView() { }

	[CompilerGenerated]
	public VehiclesCollisionPointsViewDescription get_VehiclesCollisionPointsViewDescription() { }

	[CompilerGenerated]
	public VehicleSeatTypeViewDescriptions get_VehicleSeatTypeViewDescriptions() { }

	[CompilerGenerated]
	public VendorTreeCustomNodeEnumViewDescriptions get_VendorTreeCustomNodeEnumViewDescriptions() { }

	[CompilerGenerated]
	public VendorTreeNodeViewDescriptionsVersions get_VendorTreeNodeViewDescriptionsVersions() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<VolumeProfile> get_VolumeProfile() { }

	[CompilerGenerated]
	public WeaponSkinViewDescriptions get_WeaponSkinViewDescriptions() { }

	[CompilerGenerated]
	public WeaponViewDescriptions get_WeaponViewDescriptions() { }

	[CompilerGenerated]
	private void set_AccessEntitySoundEnumViewDescriptions(AccessEntitySoundEnumViewDescriptions value) { }

	[CompilerGenerated]
	private void set_AccessEntityViewDescriptions(AccessEntityViewDescriptions value) { }

	[CompilerGenerated]
	private void set_AudioListener(LoadedComponentContent<AudioListenerView> value) { }

	[CompilerGenerated]
	private void set_BarterTraderViewDescriptions(BarterTraderViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BattleAssistanceViewDescription(BattleAssistanceViewDescription value) { }

	[CompilerGenerated]
	private void set_BattleBankContent(SoundBankContent value) { }

	[CompilerGenerated]
	private void set_BattleCharacterViewDescription(BattleCharacterViewDescription value) { }

	[CompilerGenerated]
	private void set_BattleLocalizedBankContent(SoundBankContent value) { }

	[CompilerGenerated]
	private void set_BattleStaminaViewDescription(BattleStaminaViewDescription value) { }

	[CompilerGenerated]
	private void set_BattleWeaponSkinViewDescriptions(BattleWeaponSkinViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BlindedEffectViewDescriptions(BlindedEffectViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BreachMarker3DView(PooledLoadedComponentContent<BreachMarker3DView> value) { }

	[CompilerGenerated]
	private void set_BreakableColliderHitTypeViewDescriptions(BreakableColliderHitTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BreakableColliderViewDescriptions(BreakableColliderViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BuilderGroupEnumViewDescriptions(BuilderGroupEnumViewDescriptions value) { }

	[CompilerGenerated]
	private void set_BuildingLootViewDescription(BuildingLootViewDescription value) { }

	[CompilerGenerated]
	private void set_CameraViewDescriptions(CameraViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CapturePointMarkerView(PooledLoadedComponentContent<CapturePointMarkerView> value) { }

	[CompilerGenerated]
	private void set_CargoChargeWorkbenchViewDescriptions(CargoChargeWorkbenchViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CargoExchangerViewDescriptions(CargoExchangerViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CargoExchangeWorkbenchViewDescriptions(CargoExchangeWorkbenchViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CargoOpenWorkbenchViewDescriptions(CargoOpenWorkbenchViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CargoProductionWorkbenchViewDescriptions(CargoProductionWorkbenchViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CargoSellerViewDescription(CargoSellerViewDescription value) { }

	[CompilerGenerated]
	private void set_CargoViewDescriptions(CargoViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CargoWorkbenchMarker3DView(PooledLoadedComponentContent<CargoWorkbenchMarker3DView> value) { }

	[CompilerGenerated]
	private void set_CargoWorkbenchTypeViewDescriptions(CargoWorkbenchTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CarSkinViewDescriptions(CarSkinViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CarUpgradeItemsViewDescription(CarUpgradeItemsViewDescription value) { }

	[CompilerGenerated]
	private void set_CarUpgradeSlotsViewDescription(CarUpgradeSlotsViewDescription value) { }

	[CompilerGenerated]
	private void set_CarViewDescriptions(CarViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CashWithdrawalViewDescriptions(CashWithdrawalViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CharacterLaundererViewDescription(CharacterLaundererViewDescription value) { }

	[CompilerGenerated]
	private void set_CharacterPlotMapViewDescription(MapBuildingDescription value) { }

	[CompilerGenerated]
	private void set_CharacterRoleViewDescriptions(CharacterRoleViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CharacterSexSoundEnumViewDescriptions(BattleCharacterSexSoundEnumViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ClanBattleCompetitorsTeamsSizeViewDescriptions(ClanBattleCompetitorsTeamsSizeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ClanBattleViewDescription(ClanBattleViewDescription value) { }

	[CompilerGenerated]
	private void set_ClanBattleWall(PooledLoadedComponentContent<Transform> value) { }

	[CompilerGenerated]
	private void set_ClanConquestObjectTypeViewDescriptions(ClanConquestObjectTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CodexTriggersViewDescriptions(CodexTriggersViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CollectionTableUpgradeSlotViewDescriptions(CollectionTableUpgradeSlotViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CollectionTableViewDescriptions(CollectionTableViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ColorPartyViewDescription(ColorPartyViewDescription value) { }

	[CompilerGenerated]
	private void set_CompassAlarmMarkerView(PooledLoadedComponentContent<CompassMarkerView> value) { }

	[CompilerGenerated]
	private void set_CompassPartyMarkerView(PooledLoadedComponentContent<CompassMarkerView> value) { }

	[CompilerGenerated]
	private void set_ContainersViewDescriptions(ContainersViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CopPresetViewDescriptions(CopPresetViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CopSurrenderViewDescription(CopSurrenderViewDescription value) { }

	[CompilerGenerated]
	private void set_CumulativeChargerViewDescriptions(CumulativeChargerViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CustomizerViewDescription(CustomizerViewDescription value) { }

	[CompilerGenerated]
	private void set_DeathReasonViewDescriptions(DeathReasonViewDescriptions value) { }

	[CompilerGenerated]
	private void set_DefenseBlockViewDescriptions(DefenseBlockViewDescriptions value) { }

	[CompilerGenerated]
	private void set_DetentionPointsActionTypeViewDescriptions(DetentionPointsActionTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_DoorViewDescriptions(DoorViewDescriptions value) { }

	[CompilerGenerated]
	private void set_EmotionServerAnimations(NotInstantiateLoadedContent<TextAsset> value) { }

	[CompilerGenerated]
	private void set_EmotionSpriteAtlasGroup(SpriteAtlasContent value) { }

	[CompilerGenerated]
	private void set_EmotionViewDescriptions(EmotionViewDescriptions value) { }

	[CompilerGenerated]
	private void set_EquipSlotSoundsViewDescriptions(EquipSlotSoundsViewDescriptions value) { }

	[CompilerGenerated]
	private void set_EquipSlotViewDescriptions(EquipSlotViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ExitBattleTimerView(CachedLoadedComponentContent<DeferredAlarmView> value) { }

	[CompilerGenerated]
	private void set_ExitZoneViewDescriptions(ExitZoneViewDescriptions value) { }

	[CompilerGenerated]
	private void set_FirstAidCabinetViewDescriptions(FirstAidCabinetViewDescriptions value) { }

	[CompilerGenerated]
	private void set_FlagBattleZoneWall(PooledLoadedComponentContent<Transform> value) { }

	[CompilerGenerated]
	private void set_FurnitureLootViewDescription(FurnitureLootViewDescription value) { }

	[CompilerGenerated]
	private void set_GlassBreakerView(PooledLoadedComponentContent<Transform> value) { }

	[CompilerGenerated]
	private void set_GrandHeistViewDescriptions(GrandHeistViewDescriptions value) { }

	[CompilerGenerated]
	private void set_GrenadeMarkerView(PooledLoadedComponentContent<GrenadeMarkerView> value) { }

	[CompilerGenerated]
	private void set_GrenadeViewDescriptions(GrenadeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_HandcuffView(PooledLoadedComponentContent<HandcuffView> value) { }

	[CompilerGenerated]
	private void set_HelicopterSkinViewDescriptions(HelicopterSkinViewDescriptions value) { }

	[CompilerGenerated]
	private void set_HelicopterViewDescriptions(HelicopterViewDescriptions value) { }

	[CompilerGenerated]
	private void set_HideObjectViewDescriptions(HideObjectViewDescriptions value) { }

	[CompilerGenerated]
	private void set_IconBlockRaidMarker3DView(PooledLoadedComponentContent<IconBlockRaidMarker3DView> value) { }

	[CompilerGenerated]
	private void set_IconMarker3DView(PooledLoadedComponentContent<IconMarker3DView> value) { }

	[CompilerGenerated]
	private void set_IncomingDamageNotificationView(PooledLoadedComponentContent<DamageDirectionView> value) { }

	[CompilerGenerated]
	private void set_InventorySelectedView(PooledLoadedComponentContent<InventorySelectedView> value) { }

	[CompilerGenerated]
	private void set_KeyboardContent(KeyboardBattleScreenContent value) { }

	[CompilerGenerated]
	private void set_KeyboardMousePrototypesSettingsViewDescriptions(PrototypesSettingsViewDescriptions value) { }

	[CompilerGenerated]
	private void set_KeyboardMouseSoftwareOcclusionCullingSettings(SoftwareOcclusionCullingSettings value) { }

	[CompilerGenerated]
	private void set_KeyboardMouseWaterQualitySettings(WaterQuadTreeQualitySettings value) { }

	[CompilerGenerated]
	private void set_KeyboardResourceNotificationViewDescription(ResourceNotificationViewDescription value) { }

	[CompilerGenerated]
	private void set_KillLogsViewDescription(KillLogsViewDescription value) { }

	[CompilerGenerated]
	private void set_LaptopViewDescriptions(LaptopViewDescriptions value) { }

	[CompilerGenerated]
	private void set_LocalizationKeys(LocalizationKeys value) { }

	[CompilerGenerated]
	private void set_LocationEventMarkerView(PooledLoadedComponentContent<LocationEventMapMarkerView> value) { }

	[CompilerGenerated]
	private void set_LocationEventsViewDescription(LocationEventsViewDescription value) { }

	[CompilerGenerated]
	private void set_LocationHitParticleRecyclerDescription(ParticleRecyclerDescription value) { }

	[CompilerGenerated]
	private void set_LocationViewDescriptions(LocationViewDescriptions value) { }

	[CompilerGenerated]
	private void set_LootNodeViewDescriptions(LootNodeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_LootObjectViewDescriptions(LootObjectViewDescriptions value) { }

	[CompilerGenerated]
	private void set_LootViewDescriptions(LootViewDescriptions value) { }

	[CompilerGenerated]
	private void set_MapDistrictNameView(PooledLoadedComponentContent<MapDistrictNameView> value) { }

	[CompilerGenerated]
	private void set_MapMarkerSelectionView(CachedLoadedComponentContent<MapMarkerSelectionView> value) { }

	[CompilerGenerated]
	private void set_MapMarkerView(PooledLoadedComponentContent<MapMarkerView> value) { }

	[CompilerGenerated]
	private void set_MapMarkerViewDescriptions(MapMarkerViewDescriptions value) { }

	[CompilerGenerated]
	private void set_MapViewDescription(MapViewDescription value) { }

	[CompilerGenerated]
	private void set_Marker3DViewDescriptions(Marker3DViewDescriptions value) { }

	[CompilerGenerated]
	private void set_MarkerFadeByTimerViewDescription(MarkerFadeByTimerViewDescription value) { }

	[CompilerGenerated]
	private void set_MarkerView(LoadedComponentContent<MarkerView> value) { }

	[CompilerGenerated]
	private void set_MarkerViewDescriptions(MarkerViewDescriptions value) { }

	[CompilerGenerated]
	private void set_MoneyWorkbenchViewDescription(MoneyWorkbenchViewDescription value) { }

	[CompilerGenerated]
	private void set_MovementServerAnimations(NotInstantiateLoadedContent<TextAsset> value) { }

	[CompilerGenerated]
	private void set_MovePlotMapViewDescription(MapBuildingDescription value) { }

	[CompilerGenerated]
	private void set_NoScaleUiView(LoadedComponentContent<BattleUiNoScaleView> value) { }

	[CompilerGenerated]
	private void set_NpcViewDescriptions(NpcViewDescriptions value) { }

	[CompilerGenerated]
	private void set_ParticleEffectViewDescriptions(ParticleEffectViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PingMarkerView(PooledLoadedComponentContent<PingMarkerView> value) { }

	[CompilerGenerated]
	private void set_PlanningBoardSpriteAtlasGroup(SpriteAtlasContent value) { }

	[CompilerGenerated]
	private void set_PlayerCameraViewDescriptions(PlayerCameraViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PlayerContextMenuViewDescriptions(PlayerContextMenuViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PlayerPlotMapViewDescription(MapBuildingDescription value) { }

	[CompilerGenerated]
	private void set_PlayerStateViewDescriptions(PlayerStateViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PlayerSurrenderArrestViewDescription(PlayerSurrenderArrestViewDescription value) { }

	[CompilerGenerated]
	private void set_PlotCompoundWallViewDescriptions(PlotCompoundWallViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PlotContainerViewDescriptions(PlotContainerViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PlotMainBuildingViewDescriptions(PlotMainBuildingViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PlotOutbuildingViewDescriptions(PlotOutbuildingViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PlotSchemeViewDescriptions(PlotSchemeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PlotUnlockBuilderView(PooledLoadedComponentContent<PlotUnlockBuilderView> value) { }

	[CompilerGenerated]
	private void set_PointOfInterestViewDescriptions(PointOfInterestViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PoliceBadgeViewDescriptions(PoliceBadgeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_PopUpPresentationViewDescription(PopUpPresentationViewDescription value) { }

	[CompilerGenerated]
	private void set_PresentationDialogView(CachedLoadedComponentContent<PopUpPresentationDialogView> value) { }

	[CompilerGenerated]
	private void set_ProgressMarkerView(PooledLoadedComponentContent<ProgressMarkerView> value) { }

	[CompilerGenerated]
	private void set_RadarShowingCopCarsView(CachedLoadedComponentContent<RadarShowingCopCarsView> value) { }

	[CompilerGenerated]
	private void set_RadioStationViewDescriptions(RadioStationViewDescriptions value) { }

	[CompilerGenerated]
	private void set_RevealViewDescriptions(InventoryRevealViewDescriptions value) { }

	[CompilerGenerated]
	private void set_RouletteChipViewDescriptions(RouletteChipViewDescriptions value) { }

	[CompilerGenerated]
	private void set_RouletteViewDescriptions(RouletteViewDescriptions value) { }

	[CompilerGenerated]
	private void set_RouletteWheelSoundEnumViewDescriptions(RouletteWheelSoundEnumViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SafeDoorViewDescription(SafeDoorViewDescription value) { }

	[CompilerGenerated]
	private void set_Scene(SceneContent<BattleScreenView> value) { }

	[CompilerGenerated]
	private void set_ScreamMarkerView(PooledLoadedComponentContent<ScreamMarkerView> value) { }

	[CompilerGenerated]
	private void set_SecurityPanelViewDescriptions(SecurityPanelViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SettlementBuildingViewDescriptions(SettlementBuildingViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SexesViewDescription(CharacterSexesViewDescription value) { }

	[CompilerGenerated]
	private void set_ShelvingViewDescriptions(ShelvingViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SoundMarkerViewDescriptions(SoundMarkerViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SoundsDescription(BattleUISoundsViewDescription value) { }

	[CompilerGenerated]
	private void set_SpectatorMarkerView(PooledLoadedComponentContent<SpectatorMarkerView> value) { }

	[CompilerGenerated]
	private void set_SpineAdaptationViewDescription(SpineAdaptationViewDescription value) { }

	[CompilerGenerated]
	private void set_StorageBoxViewDescriptions(StorageBoxViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SurfaceTypeViewDescriptions(LocationSurfaceTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TalkViewDescriptions(TalkViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TargetHintMarkerView(PooledLoadedComponentContent<TargetHintMarkerView> value) { }

	[CompilerGenerated]
	private void set_TargetHintViewDescriptions(TargetHintViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TargetPriorityViewDescription(TargetPriorityViewDescription value) { }

	[CompilerGenerated]
	private void set_TattooSpriteAtlasGroup(SpriteAtlasContent value) { }

	[CompilerGenerated]
	private void set_TattooUnlockScene(SceneContent<TattooUnlockSceneView> value) { }

	[CompilerGenerated]
	private void set_TextForIconMarker3DView(PooledLoadedComponentContent<IconWithTextMarker3DView> value) { }

	[CompilerGenerated]
	private void set_ThrowableItemViewDescriptions(ThrowableItemViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TimerMarker3DView(PooledLoadedComponentContent<TimerMarker3DView> value) { }

	[CompilerGenerated]
	private void set_TouchContent(TouchBattleScreenContent value) { }

	[CompilerGenerated]
	private void set_TouchPrototypesSettingsViewDescriptions(PrototypesSettingsViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TouchResourceNotificationViewDescription(ResourceNotificationViewDescription value) { }

	[CompilerGenerated]
	private void set_TouchSoftwareOcclusionCullingSettings(SoftwareOcclusionCullingSettings value) { }

	[CompilerGenerated]
	private void set_TouchWaterQualitySettings(WaterQuadTreeQualitySettings value) { }

	[CompilerGenerated]
	private void set_TrafficLightViewDescriptions(TrafficLightViewDescriptions value) { }

	[CompilerGenerated]
	private void set_UISoundEnumViewDescriptions(UISoundEnumViewDescriptions value) { }

	[CompilerGenerated]
	private void set_UsableItemViewDescriptions(UsableItemViewDescriptions value) { }

	[CompilerGenerated]
	private void set_UseHintViewDescription(UseHintViewDescription value) { }

	[CompilerGenerated]
	private void set_VehicleLootViewDescriptions(VehicleLootViewDescriptions value) { }

	[CompilerGenerated]
	private void set_VehicleMapMarkerView(PooledLoadedComponentContent<VehicleMapMarkerView> value) { }

	[CompilerGenerated]
	private void set_VehicleMarker3DView(PooledLoadedComponentContent<VehicleMarker3DView> value) { }

	[CompilerGenerated]
	private void set_VehiclesCollisionPointsViewDescription(VehiclesCollisionPointsViewDescription value) { }

	[CompilerGenerated]
	private void set_VehicleSeatTypeViewDescriptions(VehicleSeatTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_VendorTreeCustomNodeEnumViewDescriptions(VendorTreeCustomNodeEnumViewDescriptions value) { }

	[CompilerGenerated]
	private void set_VendorTreeNodeViewDescriptionsVersions(VendorTreeNodeViewDescriptionsVersions value) { }

	[CompilerGenerated]
	private void set_VolumeProfile(NotInstantiateLoadedContent<VolumeProfile> value) { }

	[CompilerGenerated]
	private void set_WeaponSkinViewDescriptions(WeaponSkinViewDescriptions value) { }

	[CompilerGenerated]
	private void set_WeaponViewDescriptions(WeaponViewDescriptions value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

