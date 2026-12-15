namespace Game.Battle;

public class BattleModel
{
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x10
	private readonly BattleConnectionModel _battleConnectionModel; //Field offset: 0x18
	public readonly IRobberLocationEventModels RobberLocationEventModels; //Field offset: 0x20
	public readonly LocationSafeDoorModel LocationSafeDoorModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly RealmVersion <RealmVersion>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TimeModel <Time>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly PlayerRotationInputModel <PlayerRotationInput>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PlayerMovementInputModel <PlayerMovementInput>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly BattleInputModel <BattleInputModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly BattleUISoundModel <UISoundModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly DebugNetModel <DebugNetModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly CarStatsDebugModel <CarStatsModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly HelicopterStatsDebugModel <HelicopterStatsModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly VehicleStatsModel <VehicleStatsModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly CheatSpawnCarModel <CheatSpawnCarModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly CheatSpawnHelicopterModel <CheatSpawnHelicopterModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IBattleEntitiesModel <BattleEntitiesModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly BattleSettingsDescription <BattleSettings>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IDataModels <DataModels>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IClanBattleCharacterTeamModel <ClanBattleCharacterTeamModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly InterpolationStatsModel <InterpolationStatsModel>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly InputsStatsModel <InputsStatsModel>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly PacketStatsModel <PacketStatsModel>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly ConnectionStatsModel <ConnectionStatsModel>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly LocationHitsModel <LocationHits>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly CharactersShotsModel <CharactersShotsModel>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly CharactersMeleeAttackModel <CharactersMeleeAttackModel>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly InputModel <SprintInputModel>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly InputModel <AimInputModel>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly AutoAimIntentionModel <AutoAimIntentionModel>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly InputModel <CrouchInputModel>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly InputModel <JumpInputModel>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly InputModel <ShotInputModel>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly InputModel <AimModeInputModel>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly InputModel <MeleeAttackInputModel>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly InputModel <UseInputModel>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly InputModel <UseHoldingInputModel>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly InputModel <InVehicleUseInputModel>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly InputModel <BackInputModel>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly InputModel <LeaveVehicle>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly InputModel <GetOutHideObject>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly InputModel <CarSirenInputModel>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly InputModel <ChatInputModel>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly InputModel <LeftShoulderViewInputModel>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly QuickSlotsInputModel <QuickSlotsInputModel>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly InventoryDialogModel <InventoryDialogModel>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly InventoryModels <InventoryModels>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly ProlongedInteractionDialogModel <ProlongedInteractionDialogModel>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly MarkersModel <MarkersModel>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly AimTargetModel <AimTargetModel>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly TargetModel <TargetModel>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly TargetModel <InVehicleTargetModel>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly InteractAreasNearPlayerModel <InteractAreasNearPlayerModel>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly PreferredTargetModel <PreferredTargetModel>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly ShotBlockedModel <ShotBlockedModel>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly PlayerContextMenuModel <PlayerContextMenu>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly InputModel <CarHandBrakeInputModel>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly MapDialogModel <MapDialogModel>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly MapMarkersModel <MapMarkersModel>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly MapConfigModel <MapConfigModel>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly ShotIntentionModel <ShotIntentionModel>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly ShotParamsModel <AutomaticShotParamsModel>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly ShotParamsModel <SingleShotParamsModel>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly ShotInputLockModel <ShotInputLockModel>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly InputIntentionModel <SprintIntentionModel>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly NetworkConnectionStatusModel <NetworkConnectionStatusModel>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly DeathScreenModel <DeathScreenModel>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly InputModel <OpenInventoryInputModel>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly InputModel <OpenMapInputModel>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly InputModel <OpenEmotionDialogInputModel>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly UnlockRequirementItemPositionModel <UnlockRequirementItemPositionModel>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly ClientCharacterSlotsModel <CharacterSlotsModel>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly PredictionExtraTimeModel <PredictionExtraTimeModel>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private readonly TargetHintObjectsModel <TargetHintObjectsModel>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly SurrenderInputModel <SurrenderInputModel>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private readonly InputModel <OfferBribeInputModel>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly InputModel <SurrenderOrderInputModel>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private readonly HideAndSeekNotificationModel <HideAndSeekNotificationModel>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly InputModel <SurrenderArrestingInputModel>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly BecomeRobberNotificationModel <BecomeRobberNotificationModel>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly InputHoldModel <BecomeRobberInputModel>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly PartyBuffModel <PartyBuffModel>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly ResourceNotificationModel <ResourceNotificationModel>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly IIncomingDebugShotsModel <IncomingDebugShots>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly IIncomingPhysicsDebugDataModel <IncomingPhysicsDebugData>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly InputModel <ForceKnockoutEndInputModel>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private readonly ObserverRequestModel <ObserverRequestModel>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private readonly DeferredOpenModel <DeferredOpenModel>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private readonly CarTrunkDistanceOpenModel <CarTrunkDistanceOpenModel>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private readonly CarUpgradesHolderOpenModel <CarUpgradesHolderOpenModel>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private readonly ShelvingsOpenModel <ShelvingsOpenModel>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly Markers3DModel <Markers3DModel>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private readonly MailIndicationModel <MailIndicationModel>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private readonly InputModel <DropCargoInputModel>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private readonly EmotionDialogModel <EmotionDialogModel>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private readonly PingMarkerCollidersModel <PingMarkerCollidersModel>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private readonly InputModel <PingInputModel>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private readonly ProlongedActionProcessModel <ProlongedActionProcessModel>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private readonly InputModel <BollardInputModel>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private readonly BollardActiveModel <BollardActiveModel>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private readonly SelectedCargoModel <SelectedCargoModel>k__BackingField; //Field offset: 0x330
	[CompilerGenerated]
	private readonly VehiclesClientModel <VehiclesModel>k__BackingField; //Field offset: 0x338
	[CompilerGenerated]
	private readonly IDelayedResponsesModel <DelayedResponsesModel>k__BackingField; //Field offset: 0x340
	[CompilerGenerated]
	private readonly LaptopDialogModel <LaptopDialogModel>k__BackingField; //Field offset: 0x348
	[CompilerGenerated]
	private readonly AchievementsDialogModel <AchievementsDialogModel>k__BackingField; //Field offset: 0x350
	[CompilerGenerated]
	private readonly BattleCameraModel <BattleCameraModel>k__BackingField; //Field offset: 0x358
	[CompilerGenerated]
	private readonly ICheatModel <CheatModel>k__BackingField; //Field offset: 0x360
	[CompilerGenerated]
	private readonly MapBuildingsModel <MapBuildingsModel>k__BackingField; //Field offset: 0x368
	[CompilerGenerated]
	private readonly ISettlementHelperModel <SettlementHelperModel>k__BackingField; //Field offset: 0x370
	[CompilerGenerated]
	private readonly SettlementModel <SettlementModel>k__BackingField; //Field offset: 0x378
	[CompilerGenerated]
	private readonly SettlementBonusModel <SettlementBonusModel>k__BackingField; //Field offset: 0x380
	[CompilerGenerated]
	private readonly WorldWaterZonesClientModel <WorldWaterZonesModel>k__BackingField; //Field offset: 0x388
	[CompilerGenerated]
	private readonly MixingCameraBlendModel <MixingCameraBlendModel>k__BackingField; //Field offset: 0x390
	[CompilerGenerated]
	private readonly CharacterInVehiclesModel <CharactersInVehiclesModel>k__BackingField; //Field offset: 0x398
	[CompilerGenerated]
	private readonly LocationPlotsViewsModel <PlotsViewModel>k__BackingField; //Field offset: 0x3A0
	[CompilerGenerated]
	private readonly RenderersCullingRoomsViewModel <RenderersCullingRoomsViewModel>k__BackingField; //Field offset: 0x3A8
	[CompilerGenerated]
	private readonly LocationPlotSpotsModel <LocationPlotSpotsModel>k__BackingField; //Field offset: 0x3B0
	[CompilerGenerated]
	private readonly CarLandingCameraShakeModel <CarLandingCameraShakeModel>k__BackingField; //Field offset: 0x3B8
	[CompilerGenerated]
	private readonly CompassMarkersModel <CompassMarkersModel>k__BackingField; //Field offset: 0x3C0
	[CompilerGenerated]
	private readonly MapDistrictNamesModel <MapDistrictNamesModel>k__BackingField; //Field offset: 0x3C8
	[CompilerGenerated]
	private readonly ClanBattleModel <ClanBattleModel>k__BackingField; //Field offset: 0x3D0
	[CompilerGenerated]
	private readonly GrenadesExplosionsModel <GrenadesExplosionsModel>k__BackingField; //Field offset: 0x3D8
	[CompilerGenerated]
	private readonly GrenadeCameraShakingModel <GrenadeCameraShakingModel>k__BackingField; //Field offset: 0x3E0
	[CompilerGenerated]
	private readonly ClanBattleDialogModel <ClanBattleDialogModel>k__BackingField; //Field offset: 0x3E8
	[CompilerGenerated]
	private readonly InputModel <OpenClanBattleDialogInputModel>k__BackingField; //Field offset: 0x3F0
	[CompilerGenerated]
	private readonly InputModel <OpenClanShowdownInputModel>k__BackingField; //Field offset: 0x3F8
	[CompilerGenerated]
	private readonly ClanBattleTeamsCacheModel <ClanBattleTeamsCacheModel>k__BackingField; //Field offset: 0x400
	[CompilerGenerated]
	private readonly CargoExchangerDialogModel <CargoExchangerDialogModel>k__BackingField; //Field offset: 0x408
	[CompilerGenerated]
	private readonly CurrencyExchangeDialogModel <CurrencyExchangeDialogModel>k__BackingField; //Field offset: 0x410
	[CompilerGenerated]
	private readonly TaxCollectionDialogModel <TaxCollectionDialogModel>k__BackingField; //Field offset: 0x418
	[CompilerGenerated]
	private readonly InputModel <RenameInputModel>k__BackingField; //Field offset: 0x420
	[CompilerGenerated]
	private readonly TaxPointMarkerModel <TaxPointMarkerModel>k__BackingField; //Field offset: 0x428
	[CompilerGenerated]
	private readonly GrenadePathModel <GrenadePathModel>k__BackingField; //Field offset: 0x430
	[CompilerGenerated]
	private readonly OverlayModel <OverlayModel>k__BackingField; //Field offset: 0x438
	[CompilerGenerated]
	private readonly RegularGridModel <RegularGridModel>k__BackingField; //Field offset: 0x440
	[CompilerGenerated]
	private readonly IPartyMemberAccessModel <PartyMemberAccessModel>k__BackingField; //Field offset: 0x448
	[CompilerGenerated]
	private readonly ObserverInputModel <ObserverModel>k__BackingField; //Field offset: 0x450
	[CompilerGenerated]
	private readonly MinimapRenderersModel <MinimapRenderersModel>k__BackingField; //Field offset: 0x458
	[CompilerGenerated]
	private readonly HashSet<ValueTuple`2<LODRule, LODUpdater>> <ModelLODControllerModel>k__BackingField; //Field offset: 0x460
	[CompilerGenerated]
	private readonly HashSet<ValueTuple`2<LODRule, LODUpdater>> <ViewLODControllerModel>k__BackingField; //Field offset: 0x468
	[CompilerGenerated]
	private readonly IVehiclesCollisionsModel <VehiclesCollisionsModel>k__BackingField; //Field offset: 0x470
	[CompilerGenerated]
	private readonly IVehicleCollisionsWithBreakableCollidersModel <VehicleCollisionsWithBreakableCollidersModel>k__BackingField; //Field offset: 0x478
	[CompilerGenerated]
	private readonly TooltipModel <TooltipModel>k__BackingField; //Field offset: 0x480
	[CompilerGenerated]
	private readonly MeshTransformationTool <MeshTransformationTool>k__BackingField; //Field offset: 0x488
	[CompilerGenerated]
	private readonly BurnoutSmokeVfxModel <BurnoutSmokeVfxModel>k__BackingField; //Field offset: 0x490
	[CompilerGenerated]
	private readonly VehicleOwnersModel <VehicleOwnersModel>k__BackingField; //Field offset: 0x498
	[CompilerGenerated]
	private readonly PlayerBattleModel <PlayerBattleModel>k__BackingField; //Field offset: 0x4A0
	[CompilerGenerated]
	private readonly ICoinsReadonlyModel <CoinsModel>k__BackingField; //Field offset: 0x4A8
	[CompilerGenerated]
	private readonly ICoinsReadonlyModel <CryptoCoinsModel>k__BackingField; //Field offset: 0x4B0
	[CompilerGenerated]
	private readonly IImprisonmentYearsReadonlyModel <ImprisonmentYearsModel>k__BackingField; //Field offset: 0x4B8
	[CompilerGenerated]
	private readonly IImprisonmentYearsReadonlyModel <ClaimedImprisonmentYearsModel>k__BackingField; //Field offset: 0x4C0
	[CompilerGenerated]
	private readonly DebtPaidByClientModel <DebtPaidModel>k__BackingField; //Field offset: 0x4C8
	[CompilerGenerated]
	private readonly BattleCharacterSlotsModel <BattleCharacterSlotsModel>k__BackingField; //Field offset: 0x4D0
	[CompilerGenerated]
	private readonly IReadBinarySerializer <ReadFromSerializer>k__BackingField; //Field offset: 0x4D8
	[CompilerGenerated]
	private readonly IReadBinarySerializer <ReadUpdateSerializer>k__BackingField; //Field offset: 0x4E0
	[CompilerGenerated]
	private readonly IWriteBinarySerializer <WriteSerializer>k__BackingField; //Field offset: 0x4E8
	[CompilerGenerated]
	private readonly IPooledBinaryWriteStream <WriteStream>k__BackingField; //Field offset: 0x4F0
	[CompilerGenerated]
	private readonly EntitiesParamsModel <EntitiesParamsModel>k__BackingField; //Field offset: 0x4F8
	[CompilerGenerated]
	private readonly LocationDescriptionEntitiesDataModel <LocationDescriptionEntitiesDataModel>k__BackingField; //Field offset: 0x500
	[CompilerGenerated]
	private readonly LocationDescriptionEntitiesModel <LocationDescriptionEntitiesModel>k__BackingField; //Field offset: 0x508
	[CompilerGenerated]
	private readonly PhysicsBodiesModel <PhysicsBodiesModel>k__BackingField; //Field offset: 0x510
	[CompilerGenerated]
	private readonly WorldEntitiesModel <WorldEntitiesModel>k__BackingField; //Field offset: 0x518
	[CompilerGenerated]
	private readonly WorldSettingsOverrideModel <WorldSettingsOverrideModel>k__BackingField; //Field offset: 0x520
	[CompilerGenerated]
	private readonly HashSet<ILoadedContent> <CharactersLoadedContents>k__BackingField; //Field offset: 0x528
	[CompilerGenerated]
	private readonly IconNotificationModel <TaxesIconNotificationModel>k__BackingField; //Field offset: 0x530
	[CompilerGenerated]
	private readonly PopUpPresentationDialogModel <PopUpPresentationDialogModel>k__BackingField; //Field offset: 0x538
	[CompilerGenerated]
	private readonly ConstraintSolverData <ConstraintSolverData>k__BackingField; //Field offset: 0x540
	[CompilerGenerated]
	private readonly SystemChatMessageSource <BattleNotificationsChat>k__BackingField; //Field offset: 0x548
	[CompilerGenerated]
	private readonly SystemChatMessageSource <BattleRulesChat>k__BackingField; //Field offset: 0x550
	[CompilerGenerated]
	private readonly PrisonAccusationDialogModel <PrisonAccusationDialogModel>k__BackingField; //Field offset: 0x558
	[CompilerGenerated]
	private readonly DebugBattleReplicationModel <DebugBattleReplicationModel>k__BackingField; //Field offset: 0x560
	[CompilerGenerated]
	private readonly InputModel <CarHornInputModel>k__BackingField; //Field offset: 0x568
	[CompilerGenerated]
	private readonly InputModel <CarBurnoutInputModel>k__BackingField; //Field offset: 0x570
	[CompilerGenerated]
	private readonly LocationEventModel <LocationEventModel>k__BackingField; //Field offset: 0x578
	[CompilerGenerated]
	private readonly ResetBuildingsListModel <ResetBuildingsListModel>k__BackingField; //Field offset: 0x580
	[CompilerGenerated]
	private readonly ParticleEffectsModel <ParticleEffectsModel>k__BackingField; //Field offset: 0x588
	[CompilerGenerated]
	private readonly ClanProtectingInfoDialogModel <ClanProtectingInfoDialogModel>k__BackingField; //Field offset: 0x590
	[CompilerGenerated]
	private readonly RentPlotDialogModel <RentPlotDialogModel>k__BackingField; //Field offset: 0x598
	[CompilerGenerated]
	private readonly OpenBankAccountDialogModel <OpenBankAccountDialogModel>k__BackingField; //Field offset: 0x5A0
	[CompilerGenerated]
	private readonly KillLogsModel <KillLogsModel>k__BackingField; //Field offset: 0x5A8
	[CompilerGenerated]
	private readonly VisibleRobbersModel <VisibleRobbersModel>k__BackingField; //Field offset: 0x5B0
	[CompilerGenerated]
	private readonly HighlightedBuildingsModel <HighlightedBuildingsModel>k__BackingField; //Field offset: 0x5B8
	[CompilerGenerated]
	private readonly SwitchRealmDialogModel <SwitchRealmDialogModel>k__BackingField; //Field offset: 0x5C0
	[CompilerGenerated]
	private readonly CommunitySelectionDialogModel <CommunitySelectionDialogModel>k__BackingField; //Field offset: 0x5C8
	[CompilerGenerated]
	private readonly SoundMarkersModel <SoundMarkersModel>k__BackingField; //Field offset: 0x5D0
	[CompilerGenerated]
	private readonly ContentCacheModel <ContentCache>k__BackingField; //Field offset: 0x5D8
	[CompilerGenerated]
	private readonly BarterDialogModel <BarterDialogModel>k__BackingField; //Field offset: 0x5E0
	[CompilerGenerated]
	private readonly CopEquipDialogModel <CopEquipDialogModel>k__BackingField; //Field offset: 0x5E8
	[CompilerGenerated]
	private readonly LocationSoundsModel <LocationSoundsModel>k__BackingField; //Field offset: 0x5F0
	[CompilerGenerated]
	private readonly ILocationBuilderPlotsCollidersModel <PlotsCollidersModel>k__BackingField; //Field offset: 0x5F8
	[CompilerGenerated]
	private readonly ILocationBuilderPlotsDamageZonesModel <PlotsDamageZonesModel>k__BackingField; //Field offset: 0x600
	[CompilerGenerated]
	private readonly BattleAlarmMarkersModel <BattleAlarmMarkersModel>k__BackingField; //Field offset: 0x608
	[CompilerGenerated]
	private readonly DelayedInputActionModel <DelayedUseActionModel>k__BackingField; //Field offset: 0x610
	[CompilerGenerated]
	private readonly VendorTreeDialogModel <VendorTreeDialogModel>k__BackingField; //Field offset: 0x618
	[CompilerGenerated]
	private readonly TalkDialogModel <TalkDialogModel>k__BackingField; //Field offset: 0x620
	[CompilerGenerated]
	private readonly RouletteDialogModel <RouletteDialogModel>k__BackingField; //Field offset: 0x628
	[CompilerGenerated]
	private readonly VoiceChatBattleRoomModel <VoiceChatBattleRoomModel>k__BackingField; //Field offset: 0x630
	[CompilerGenerated]
	private readonly InputModel <VoiceChatInputModel>k__BackingField; //Field offset: 0x638
	[CompilerGenerated]
	private readonly TargetSubsystemsResultModel <TargetSubsystemsResultModel>k__BackingField; //Field offset: 0x640
	[CompilerGenerated]
	private readonly ZoomLevelActions <ZoomLevelActions>k__BackingField; //Field offset: 0x648
	[CompilerGenerated]
	private readonly CommonProlongedInteractionHandlersModel <CommonProlongedInteractionHandlers>k__BackingField; //Field offset: 0x650

	public AchievementsDialogModel AchievementsDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel AimInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel AimModeInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AimTargetModel AimTargetModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AutoAimIntentionModel AutoAimIntentionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShotParamsModel AutomaticShotParamsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel BackInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BarterDialogModel BarterDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleAlarmMarkersModel BattleAlarmMarkersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCameraModel BattleCameraModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterSlotsModel BattleCharacterSlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IBattleEntitiesModel BattleEntitiesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleInputModel BattleInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SystemChatMessageSource BattleNotificationsChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SystemChatMessageSource BattleRulesChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleSettingsDescription BattleSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputHoldModel BecomeRobberInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BecomeRobberNotificationModel BecomeRobberNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BollardActiveModel BollardActiveModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel BollardInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BurnoutSmokeVfxModel BurnoutSmokeVfxModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel CarBurnoutInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoExchangerDialogModel CargoExchangerDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel CarHandBrakeInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel CarHornInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarLandingCameraShakeModel CarLandingCameraShakeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel CarSirenInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarStatsDebugModel CarStatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarTrunkDistanceOpenModel CarTrunkDistanceOpenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarUpgradesHolderOpenModel CarUpgradesHolderOpenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterInVehiclesModel CharactersInVehiclesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HashSet<ILoadedContent> CharactersLoadedContents
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClientCharacterSlotsModel CharacterSlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharactersMeleeAttackModel CharactersMeleeAttackModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharactersShotsModel CharactersShotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel ChatInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICheatModel CheatModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CheatSpawnCarModel CheatSpawnCarModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CheatSpawnHelicopterModel CheatSpawnHelicopterModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IImprisonmentYearsReadonlyModel ClaimedImprisonmentYearsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IClanBattleCharacterTeamModel ClanBattleCharacterTeamModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanBattleDialogModel ClanBattleDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanBattleModel ClanBattleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanBattleTeamsCacheModel ClanBattleTeamsCacheModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ClanProtectingInfoDialogModel ClanProtectingInfoDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICoinsReadonlyModel CoinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CommonProlongedInteractionHandlersModel CommonProlongedInteractionHandlers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CommunitySelectionDialogModel CommunitySelectionDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CompassMarkersModel CompassMarkersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ConnectionStatsModel ConnectionStatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ConstraintSolverData ConstraintSolverData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ContentCacheModel ContentCache
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CopEquipDialogModel CopEquipDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel CrouchInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICoinsReadonlyModel CryptoCoinsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CurrencyExchangeDialogModel CurrencyExchangeDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDataModels DataModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DeathScreenModel DeathScreenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DebtPaidByClientModel DebtPaidModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DebugBattleReplicationModel DebugBattleReplicationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DebugNetModel DebugNetModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DeferredOpenModel DeferredOpenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDelayedResponsesModel DelayedResponsesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DelayedInputActionModel DelayedUseActionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel DropCargoInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EmotionDialogModel EmotionDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EntitiesParamsModel EntitiesParamsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel ForceKnockoutEndInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel GetOutHideObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GrenadeCameraShakingModel GrenadeCameraShakingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GrenadePathModel GrenadePathModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GrenadesExplosionsModel GrenadesExplosionsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasBattle
	{
		 get { } //Length: 86
	}

	public HelicopterStatsDebugModel HelicopterStatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HideAndSeekNotificationModel HideAndSeekNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HighlightedBuildingsModel HighlightedBuildingsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IImprisonmentYearsReadonlyModel ImprisonmentYearsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IIncomingDebugShotsModel IncomingDebugShots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IIncomingPhysicsDebugDataModel IncomingPhysicsDebugData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputsStatsModel InputsStatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InteractAreasNearPlayerModel InteractAreasNearPlayerModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InterpolationStatsModel InterpolationStatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetModel InVehicleTargetModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel InVehicleUseInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryDialogModel InventoryDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryModels InventoryModels
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel JumpInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public KillLogsModel KillLogsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LaptopDialogModel LaptopDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel LeaveVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel LeftShoulderViewInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationDescription LocationDescription
	{
		 get { } //Length: 29
	}

	public LocationDescriptionEntitiesDataModel LocationDescriptionEntitiesDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationDescriptionEntitiesModel LocationDescriptionEntitiesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationEventModel LocationEventModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationHitsModel LocationHits
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationPlotSpotsModel LocationPlotSpotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationSoundsModel LocationSoundsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MailIndicationModel MailIndicationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MapBuildingsModel MapBuildingsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MapConfigModel MapConfigModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MapDialogModel MapDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MapDistrictNamesModel MapDistrictNamesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MapMarkersModel MapMarkersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Markers3DModel Markers3DModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MarkersModel MarkersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel MeleeAttackInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MeshTransformationTool MeshTransformationTool
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MinimapRenderersModel MinimapRenderersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MixingCameraBlendModel MixingCameraBlendModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HashSet<ValueTuple`2<LODRule, LODUpdater>> ModelLODControllerModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkConnectionStatusModel NetworkConnectionStatusModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ObserverInputModel ObserverModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ObserverRequestModel ObserverRequestModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OfferBribeInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OpenBankAccountDialogModel OpenBankAccountDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenClanBattleDialogInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenClanShowdownInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenEmotionDialogInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenInventoryInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel OpenMapInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OverlayModel OverlayModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PacketStatsModel PacketStatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ParticleEffectsModel ParticleEffectsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PartyBuffModel PartyBuffModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPartyMemberAccessModel PartyMemberAccessModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PhysicsBodiesModel PhysicsBodiesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel PingInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PingMarkerCollidersModel PingMarkerCollidersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerBattleModel PlayerBattleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerContextMenuModel PlayerContextMenu
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerMovementInputModel PlayerMovementInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRotationInputModel PlayerRotationInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ILocationBuilderPlotsCollidersModel PlotsCollidersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ILocationBuilderPlotsDamageZonesModel PlotsDamageZonesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LocationPlotsViewsModel PlotsViewModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PopUpPresentationDialogModel PopUpPresentationDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PredictionExtraTimeModel PredictionExtraTimeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PreferredTargetModel PreferredTargetModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrisonAccusationDialogModel PrisonAccusationDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ProlongedActionProcessModel ProlongedActionProcessModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ProlongedInteractionDialogModel ProlongedInteractionDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public QuickSlotsInputModel QuickSlotsInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadBinarySerializer ReadFromSerializer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadBinarySerializer ReadUpdateSerializer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmVersion RealmVersion
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RegularGridModel RegularGridModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel RenameInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RenderersCullingRoomsViewModel RenderersCullingRoomsViewModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RentPlotDialogModel RentPlotDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ResetBuildingsListModel ResetBuildingsListModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ResourceNotificationModel ResourceNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RouletteDialogModel RouletteDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SectorDescription SectorDescription
	{
		 get { } //Length: 29
	}

	public SelectedCargoModel SelectedCargoModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SettlementBonusModel SettlementBonusModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ISettlementHelperModel SettlementHelperModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SettlementModel SettlementModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShelvingsOpenModel ShelvingsOpenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShotBlockedModel ShotBlockedModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShotInputLockModel ShotInputLockModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel ShotInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShotIntentionModel ShotIntentionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShotParamsModel SingleShotParamsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SoundMarkersModel SoundMarkersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel SprintInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputIntentionModel SprintIntentionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel SurrenderArrestingInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SurrenderInputModel SurrenderInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel SurrenderOrderInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SwitchRealmDialogModel SwitchRealmDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TalkDialogModel TalkDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetHintObjectsModel TargetHintObjectsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetModel TargetModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetSubsystemsResultModel TargetSubsystemsResultModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TaxCollectionDialogModel TaxCollectionDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IconNotificationModel TaxesIconNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TaxPointMarkerModel TaxPointMarkerModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimeModel Time
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TooltipModel TooltipModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleUISoundModel UISoundModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnlockRequirementItemPositionModel UnlockRequirementItemPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel UseHoldingInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel UseInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IVehicleCollisionsWithBreakableCollidersModel VehicleCollisionsWithBreakableCollidersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleOwnersModel VehicleOwnersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IVehiclesCollisionsModel VehiclesCollisionsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehiclesClientModel VehiclesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleStatsModel VehicleStatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeDialogModel VendorTreeDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HashSet<ValueTuple`2<LODRule, LODUpdater>> ViewLODControllerModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VisibleRobbersModel VisibleRobbersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VoiceChatBattleRoomModel VoiceChatBattleRoomModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel VoiceChatInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WorldEntitiesModel WorldEntitiesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WorldSettingsOverrideModel WorldSettingsOverrideModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WorldWaterZonesClientModel WorldWaterZonesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IWriteBinarySerializer WriteSerializer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPooledBinaryWriteStream WriteStream
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ZoomLevelActions ZoomLevelActions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleModel(INow now, RegionUserBattleRoomModel battleRoomModel, BattleSettingsDescription battleSettings, LocationScreenViewModel locationScreenViewModel, DataModels dataModels, GlobalModel globalModel, BattleScreenContent battleScreenContent, IRobberLocationEventModels robberLocationEventModels, PhysicsSceneModel physicsSceneModel, ShooterData shooterData, ContentCacheModel contentCache, RoomConnectionInfo battleConnectionInfo) { }

	[CompilerGenerated]
	public AchievementsDialogModel get_AchievementsDialogModel() { }

	[CompilerGenerated]
	public InputModel get_AimInputModel() { }

	[CompilerGenerated]
	public InputModel get_AimModeInputModel() { }

	[CompilerGenerated]
	public AimTargetModel get_AimTargetModel() { }

	[CompilerGenerated]
	public AutoAimIntentionModel get_AutoAimIntentionModel() { }

	[CompilerGenerated]
	public ShotParamsModel get_AutomaticShotParamsModel() { }

	[CompilerGenerated]
	public InputModel get_BackInputModel() { }

	[CompilerGenerated]
	public BarterDialogModel get_BarterDialogModel() { }

	[CompilerGenerated]
	public BattleAlarmMarkersModel get_BattleAlarmMarkersModel() { }

	[CompilerGenerated]
	public BattleCameraModel get_BattleCameraModel() { }

	[CompilerGenerated]
	public BattleCharacterSlotsModel get_BattleCharacterSlotsModel() { }

	[CompilerGenerated]
	public IBattleEntitiesModel get_BattleEntitiesModel() { }

	[CompilerGenerated]
	public BattleInputModel get_BattleInputModel() { }

	[CompilerGenerated]
	public SystemChatMessageSource get_BattleNotificationsChat() { }

	[CompilerGenerated]
	public SystemChatMessageSource get_BattleRulesChat() { }

	[CompilerGenerated]
	public BattleSettingsDescription get_BattleSettings() { }

	[CompilerGenerated]
	public InputHoldModel get_BecomeRobberInputModel() { }

	[CompilerGenerated]
	public BecomeRobberNotificationModel get_BecomeRobberNotificationModel() { }

	[CompilerGenerated]
	public BollardActiveModel get_BollardActiveModel() { }

	[CompilerGenerated]
	public InputModel get_BollardInputModel() { }

	[CompilerGenerated]
	public BurnoutSmokeVfxModel get_BurnoutSmokeVfxModel() { }

	[CompilerGenerated]
	public InputModel get_CarBurnoutInputModel() { }

	[CompilerGenerated]
	public CargoExchangerDialogModel get_CargoExchangerDialogModel() { }

	[CompilerGenerated]
	public InputModel get_CarHandBrakeInputModel() { }

	[CompilerGenerated]
	public InputModel get_CarHornInputModel() { }

	[CompilerGenerated]
	public CarLandingCameraShakeModel get_CarLandingCameraShakeModel() { }

	[CompilerGenerated]
	public InputModel get_CarSirenInputModel() { }

	[CompilerGenerated]
	public CarStatsDebugModel get_CarStatsModel() { }

	[CompilerGenerated]
	public CarTrunkDistanceOpenModel get_CarTrunkDistanceOpenModel() { }

	[CompilerGenerated]
	public CarUpgradesHolderOpenModel get_CarUpgradesHolderOpenModel() { }

	[CompilerGenerated]
	public CharacterInVehiclesModel get_CharactersInVehiclesModel() { }

	[CompilerGenerated]
	public HashSet<ILoadedContent> get_CharactersLoadedContents() { }

	[CompilerGenerated]
	public ClientCharacterSlotsModel get_CharacterSlotsModel() { }

	[CompilerGenerated]
	public CharactersMeleeAttackModel get_CharactersMeleeAttackModel() { }

	[CompilerGenerated]
	public CharactersShotsModel get_CharactersShotsModel() { }

	[CompilerGenerated]
	public InputModel get_ChatInputModel() { }

	[CompilerGenerated]
	public ICheatModel get_CheatModel() { }

	[CompilerGenerated]
	public CheatSpawnCarModel get_CheatSpawnCarModel() { }

	[CompilerGenerated]
	public CheatSpawnHelicopterModel get_CheatSpawnHelicopterModel() { }

	[CompilerGenerated]
	public IImprisonmentYearsReadonlyModel get_ClaimedImprisonmentYearsModel() { }

	[CompilerGenerated]
	public IClanBattleCharacterTeamModel get_ClanBattleCharacterTeamModel() { }

	[CompilerGenerated]
	public ClanBattleDialogModel get_ClanBattleDialogModel() { }

	[CompilerGenerated]
	public ClanBattleModel get_ClanBattleModel() { }

	[CompilerGenerated]
	public ClanBattleTeamsCacheModel get_ClanBattleTeamsCacheModel() { }

	[CompilerGenerated]
	public ClanProtectingInfoDialogModel get_ClanProtectingInfoDialogModel() { }

	[CompilerGenerated]
	public ICoinsReadonlyModel get_CoinsModel() { }

	[CompilerGenerated]
	public CommonProlongedInteractionHandlersModel get_CommonProlongedInteractionHandlers() { }

	[CompilerGenerated]
	public CommunitySelectionDialogModel get_CommunitySelectionDialogModel() { }

	[CompilerGenerated]
	public CompassMarkersModel get_CompassMarkersModel() { }

	[CompilerGenerated]
	public ConnectionStatsModel get_ConnectionStatsModel() { }

	[CompilerGenerated]
	public ConstraintSolverData get_ConstraintSolverData() { }

	[CompilerGenerated]
	public ContentCacheModel get_ContentCache() { }

	[CompilerGenerated]
	public CopEquipDialogModel get_CopEquipDialogModel() { }

	[CompilerGenerated]
	public InputModel get_CrouchInputModel() { }

	[CompilerGenerated]
	public ICoinsReadonlyModel get_CryptoCoinsModel() { }

	[CompilerGenerated]
	public CurrencyExchangeDialogModel get_CurrencyExchangeDialogModel() { }

	[CompilerGenerated]
	public IDataModels get_DataModels() { }

	[CompilerGenerated]
	public DeathScreenModel get_DeathScreenModel() { }

	[CompilerGenerated]
	public DebtPaidByClientModel get_DebtPaidModel() { }

	[CompilerGenerated]
	public DebugBattleReplicationModel get_DebugBattleReplicationModel() { }

	[CompilerGenerated]
	public DebugNetModel get_DebugNetModel() { }

	[CompilerGenerated]
	public DeferredOpenModel get_DeferredOpenModel() { }

	[CompilerGenerated]
	public IDelayedResponsesModel get_DelayedResponsesModel() { }

	[CompilerGenerated]
	public DelayedInputActionModel get_DelayedUseActionModel() { }

	[CompilerGenerated]
	public InputModel get_DropCargoInputModel() { }

	[CompilerGenerated]
	public EmotionDialogModel get_EmotionDialogModel() { }

	[CompilerGenerated]
	public EntitiesParamsModel get_EntitiesParamsModel() { }

	[CompilerGenerated]
	public InputModel get_ForceKnockoutEndInputModel() { }

	[CompilerGenerated]
	public InputModel get_GetOutHideObject() { }

	[CompilerGenerated]
	public GrenadeCameraShakingModel get_GrenadeCameraShakingModel() { }

	[CompilerGenerated]
	public GrenadePathModel get_GrenadePathModel() { }

	[CompilerGenerated]
	public GrenadesExplosionsModel get_GrenadesExplosionsModel() { }

	public bool get_HasBattle() { }

	[CompilerGenerated]
	public HelicopterStatsDebugModel get_HelicopterStatsModel() { }

	[CompilerGenerated]
	public HideAndSeekNotificationModel get_HideAndSeekNotificationModel() { }

	[CompilerGenerated]
	public HighlightedBuildingsModel get_HighlightedBuildingsModel() { }

	[CompilerGenerated]
	public IImprisonmentYearsReadonlyModel get_ImprisonmentYearsModel() { }

	[CompilerGenerated]
	public IIncomingDebugShotsModel get_IncomingDebugShots() { }

	[CompilerGenerated]
	public IIncomingPhysicsDebugDataModel get_IncomingPhysicsDebugData() { }

	[CompilerGenerated]
	public InputsStatsModel get_InputsStatsModel() { }

	[CompilerGenerated]
	public InteractAreasNearPlayerModel get_InteractAreasNearPlayerModel() { }

	[CompilerGenerated]
	public InterpolationStatsModel get_InterpolationStatsModel() { }

	[CompilerGenerated]
	public TargetModel get_InVehicleTargetModel() { }

	[CompilerGenerated]
	public InputModel get_InVehicleUseInputModel() { }

	[CompilerGenerated]
	public InventoryDialogModel get_InventoryDialogModel() { }

	[CompilerGenerated]
	public InventoryModels get_InventoryModels() { }

	[CompilerGenerated]
	public InputModel get_JumpInputModel() { }

	[CompilerGenerated]
	public KillLogsModel get_KillLogsModel() { }

	[CompilerGenerated]
	public LaptopDialogModel get_LaptopDialogModel() { }

	[CompilerGenerated]
	public InputModel get_LeaveVehicle() { }

	[CompilerGenerated]
	public InputModel get_LeftShoulderViewInputModel() { }

	public LocationDescription get_LocationDescription() { }

	[CompilerGenerated]
	public LocationDescriptionEntitiesDataModel get_LocationDescriptionEntitiesDataModel() { }

	[CompilerGenerated]
	public LocationDescriptionEntitiesModel get_LocationDescriptionEntitiesModel() { }

	[CompilerGenerated]
	public LocationEventModel get_LocationEventModel() { }

	[CompilerGenerated]
	public LocationHitsModel get_LocationHits() { }

	[CompilerGenerated]
	public LocationPlotSpotsModel get_LocationPlotSpotsModel() { }

	[CompilerGenerated]
	public LocationSoundsModel get_LocationSoundsModel() { }

	[CompilerGenerated]
	public MailIndicationModel get_MailIndicationModel() { }

	[CompilerGenerated]
	public MapBuildingsModel get_MapBuildingsModel() { }

	[CompilerGenerated]
	public MapConfigModel get_MapConfigModel() { }

	[CompilerGenerated]
	public MapDialogModel get_MapDialogModel() { }

	[CompilerGenerated]
	public MapDistrictNamesModel get_MapDistrictNamesModel() { }

	[CompilerGenerated]
	public MapMarkersModel get_MapMarkersModel() { }

	[CompilerGenerated]
	public Markers3DModel get_Markers3DModel() { }

	[CompilerGenerated]
	public MarkersModel get_MarkersModel() { }

	[CompilerGenerated]
	public InputModel get_MeleeAttackInputModel() { }

	[CompilerGenerated]
	public MeshTransformationTool get_MeshTransformationTool() { }

	[CompilerGenerated]
	public MinimapRenderersModel get_MinimapRenderersModel() { }

	[CompilerGenerated]
	public MixingCameraBlendModel get_MixingCameraBlendModel() { }

	[CompilerGenerated]
	public HashSet<ValueTuple`2<LODRule, LODUpdater>> get_ModelLODControllerModel() { }

	[CompilerGenerated]
	public NetworkConnectionStatusModel get_NetworkConnectionStatusModel() { }

	[CompilerGenerated]
	public ObserverInputModel get_ObserverModel() { }

	[CompilerGenerated]
	public ObserverRequestModel get_ObserverRequestModel() { }

	[CompilerGenerated]
	public InputModel get_OfferBribeInputModel() { }

	[CompilerGenerated]
	public OpenBankAccountDialogModel get_OpenBankAccountDialogModel() { }

	[CompilerGenerated]
	public InputModel get_OpenClanBattleDialogInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenClanShowdownInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenEmotionDialogInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenInventoryInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenMapInputModel() { }

	[CompilerGenerated]
	public OverlayModel get_OverlayModel() { }

	[CompilerGenerated]
	public PacketStatsModel get_PacketStatsModel() { }

	[CompilerGenerated]
	public ParticleEffectsModel get_ParticleEffectsModel() { }

	[CompilerGenerated]
	public PartyBuffModel get_PartyBuffModel() { }

	[CompilerGenerated]
	public IPartyMemberAccessModel get_PartyMemberAccessModel() { }

	[CompilerGenerated]
	public PhysicsBodiesModel get_PhysicsBodiesModel() { }

	[CompilerGenerated]
	public InputModel get_PingInputModel() { }

	[CompilerGenerated]
	public PingMarkerCollidersModel get_PingMarkerCollidersModel() { }

	[CompilerGenerated]
	public PlayerBattleModel get_PlayerBattleModel() { }

	[CompilerGenerated]
	public PlayerContextMenuModel get_PlayerContextMenu() { }

	[CompilerGenerated]
	public PlayerMovementInputModel get_PlayerMovementInput() { }

	[CompilerGenerated]
	public PlayerRotationInputModel get_PlayerRotationInput() { }

	[CompilerGenerated]
	public ILocationBuilderPlotsCollidersModel get_PlotsCollidersModel() { }

	[CompilerGenerated]
	public ILocationBuilderPlotsDamageZonesModel get_PlotsDamageZonesModel() { }

	[CompilerGenerated]
	public LocationPlotsViewsModel get_PlotsViewModel() { }

	[CompilerGenerated]
	public PopUpPresentationDialogModel get_PopUpPresentationDialogModel() { }

	[CompilerGenerated]
	public PredictionExtraTimeModel get_PredictionExtraTimeModel() { }

	[CompilerGenerated]
	public PreferredTargetModel get_PreferredTargetModel() { }

	[CompilerGenerated]
	public PrisonAccusationDialogModel get_PrisonAccusationDialogModel() { }

	[CompilerGenerated]
	public ProlongedActionProcessModel get_ProlongedActionProcessModel() { }

	[CompilerGenerated]
	public ProlongedInteractionDialogModel get_ProlongedInteractionDialogModel() { }

	[CompilerGenerated]
	public QuickSlotsInputModel get_QuickSlotsInputModel() { }

	[CompilerGenerated]
	public IReadBinarySerializer get_ReadFromSerializer() { }

	[CompilerGenerated]
	public IReadBinarySerializer get_ReadUpdateSerializer() { }

	[CompilerGenerated]
	public RealmVersion get_RealmVersion() { }

	[CompilerGenerated]
	public RegularGridModel get_RegularGridModel() { }

	[CompilerGenerated]
	public InputModel get_RenameInputModel() { }

	[CompilerGenerated]
	public RenderersCullingRoomsViewModel get_RenderersCullingRoomsViewModel() { }

	[CompilerGenerated]
	public RentPlotDialogModel get_RentPlotDialogModel() { }

	[CompilerGenerated]
	public ResetBuildingsListModel get_ResetBuildingsListModel() { }

	[CompilerGenerated]
	public ResourceNotificationModel get_ResourceNotificationModel() { }

	[CompilerGenerated]
	public RouletteDialogModel get_RouletteDialogModel() { }

	public SectorDescription get_SectorDescription() { }

	[CompilerGenerated]
	public SelectedCargoModel get_SelectedCargoModel() { }

	[CompilerGenerated]
	public SettlementBonusModel get_SettlementBonusModel() { }

	[CompilerGenerated]
	public ISettlementHelperModel get_SettlementHelperModel() { }

	[CompilerGenerated]
	public SettlementModel get_SettlementModel() { }

	[CompilerGenerated]
	public ShelvingsOpenModel get_ShelvingsOpenModel() { }

	[CompilerGenerated]
	public ShotBlockedModel get_ShotBlockedModel() { }

	[CompilerGenerated]
	public ShotInputLockModel get_ShotInputLockModel() { }

	[CompilerGenerated]
	public InputModel get_ShotInputModel() { }

	[CompilerGenerated]
	public ShotIntentionModel get_ShotIntentionModel() { }

	[CompilerGenerated]
	public ShotParamsModel get_SingleShotParamsModel() { }

	[CompilerGenerated]
	public SoundMarkersModel get_SoundMarkersModel() { }

	[CompilerGenerated]
	public InputModel get_SprintInputModel() { }

	[CompilerGenerated]
	public InputIntentionModel get_SprintIntentionModel() { }

	[CompilerGenerated]
	public InputModel get_SurrenderArrestingInputModel() { }

	[CompilerGenerated]
	public SurrenderInputModel get_SurrenderInputModel() { }

	[CompilerGenerated]
	public InputModel get_SurrenderOrderInputModel() { }

	[CompilerGenerated]
	public SwitchRealmDialogModel get_SwitchRealmDialogModel() { }

	[CompilerGenerated]
	public TalkDialogModel get_TalkDialogModel() { }

	[CompilerGenerated]
	public TargetHintObjectsModel get_TargetHintObjectsModel() { }

	[CompilerGenerated]
	public TargetModel get_TargetModel() { }

	[CompilerGenerated]
	public TargetSubsystemsResultModel get_TargetSubsystemsResultModel() { }

	[CompilerGenerated]
	public TaxCollectionDialogModel get_TaxCollectionDialogModel() { }

	[CompilerGenerated]
	public IconNotificationModel get_TaxesIconNotificationModel() { }

	[CompilerGenerated]
	public TaxPointMarkerModel get_TaxPointMarkerModel() { }

	[CompilerGenerated]
	public TimeModel get_Time() { }

	[CompilerGenerated]
	public TooltipModel get_TooltipModel() { }

	[CompilerGenerated]
	public BattleUISoundModel get_UISoundModel() { }

	[CompilerGenerated]
	public UnlockRequirementItemPositionModel get_UnlockRequirementItemPositionModel() { }

	[CompilerGenerated]
	public InputModel get_UseHoldingInputModel() { }

	[CompilerGenerated]
	public InputModel get_UseInputModel() { }

	[CompilerGenerated]
	public IVehicleCollisionsWithBreakableCollidersModel get_VehicleCollisionsWithBreakableCollidersModel() { }

	[CompilerGenerated]
	public VehicleOwnersModel get_VehicleOwnersModel() { }

	[CompilerGenerated]
	public IVehiclesCollisionsModel get_VehiclesCollisionsModel() { }

	[CompilerGenerated]
	public VehiclesClientModel get_VehiclesModel() { }

	[CompilerGenerated]
	public VehicleStatsModel get_VehicleStatsModel() { }

	[CompilerGenerated]
	public VendorTreeDialogModel get_VendorTreeDialogModel() { }

	[CompilerGenerated]
	public HashSet<ValueTuple`2<LODRule, LODUpdater>> get_ViewLODControllerModel() { }

	[CompilerGenerated]
	public VisibleRobbersModel get_VisibleRobbersModel() { }

	[CompilerGenerated]
	public VoiceChatBattleRoomModel get_VoiceChatBattleRoomModel() { }

	[CompilerGenerated]
	public InputModel get_VoiceChatInputModel() { }

	[CompilerGenerated]
	public WorldEntitiesModel get_WorldEntitiesModel() { }

	[CompilerGenerated]
	public WorldSettingsOverrideModel get_WorldSettingsOverrideModel() { }

	[CompilerGenerated]
	public WorldWaterZonesClientModel get_WorldWaterZonesModel() { }

	[CompilerGenerated]
	public IWriteBinarySerializer get_WriteSerializer() { }

	[CompilerGenerated]
	public IPooledBinaryWriteStream get_WriteStream() { }

	[CompilerGenerated]
	public ZoomLevelActions get_ZoomLevelActions() { }

}

