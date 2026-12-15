namespace ClientCore.Prediction.PredictableWorld;

public class PredictableWorld : IPredictableWorld
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<StopFireSystem> <>9__201_2; //Field offset: 0x8
		public static Func<FinishAimStateSystem> <>9__201_3; //Field offset: 0x10
		public static Func<FinishReloadSystem> <>9__201_4; //Field offset: 0x18
		public static Func<FinishUseItemSystem> <>9__201_5; //Field offset: 0x20
		public static Func<FinishThrowItemSystem> <>9__201_6; //Field offset: 0x28
		public static Func<FinishInventoryUseItemSystem> <>9__201_7; //Field offset: 0x30
		public static Func<FinishQuickSlotSelectionSystem> <>9__201_8; //Field offset: 0x38
		public static Func<FinishArrestGettingUpSystem> <>9__201_9; //Field offset: 0x40
		public static Func<StopBecomeRobberSystem> <>9__201_11; //Field offset: 0x48
		public static Func<StopMeleeAttackSystem> <>9__201_12; //Field offset: 0x50
		public static Func<ClearAfterKnockoutDelaySystem> <>9__201_13; //Field offset: 0x58
		public static Func<WeaponAutoReloadSystem> <>9__201_14; //Field offset: 0x60
		public static Func<ContextMenuUseSystem> <>9__201_15; //Field offset: 0x68
		public static Func<CarControllerClearInputSystem> <>9__201_20; //Field offset: 0x70
		public static Func<HelicopterControllerApplyHelicopterInputByPartialPredictionSystem> <>9__201_26; //Field offset: 0x78
		public static Func<SurrenderCommandSystem> <>9__201_29; //Field offset: 0x80
		public static Func<PredictVehicleEnterSystem> <>9__201_33; //Field offset: 0x88
		public static Func<VehicleLeaveRequestSystem> <>9__201_34; //Field offset: 0x90
		public static Func<StartUseItemSystem> <>9__201_39; //Field offset: 0x98
		public static Func<StartThrowItemSystem> <>9__201_40; //Field offset: 0xA0
		public static Func<StartInventoryUseItemSystem> <>9__201_41; //Field offset: 0xA8
		public static Func<AimCooldownSystem> <>9__201_42; //Field offset: 0xB0
		public static Func<StartAimStateSystem> <>9__201_43; //Field offset: 0xB8
		public static Func<AimModeSystem> <>9__201_44; //Field offset: 0xC0
		public static Func<ShotInterpolationSystem> <>9__201_45; //Field offset: 0xC8
		public static Func<StartMeleeAttackSystem> <>9__201_46; //Field offset: 0xD0
		public static Func<FireSystem> <>9__201_47; //Field offset: 0xD8
		public static Func<StartBattleStanceSystem> <>9__201_48; //Field offset: 0xE0
		public static Func<StartArmedSystem> <>9__201_49; //Field offset: 0xE8
		public static Func<FinishBattleStanceSystem> <>9__201_50; //Field offset: 0xF0
		public static Func<FinishArmedSystem> <>9__201_51; //Field offset: 0xF8
		public static Func<VehicleEngineSystem> <>9__201_54; //Field offset: 0x100
		public static Func<HelicopterControllerStateSystem> <>9__201_57; //Field offset: 0x108
		public static Func<CarControllerCombinedFrictionSystem> <>9__201_73; //Field offset: 0x110
		public static Func<CarControllerBlockedFrictionSystem> <>9__201_74; //Field offset: 0x118
		public static Func<CarControllerBurnoutFrictionSystem> <>9__201_75; //Field offset: 0x120
		public static Func<CharacterInsideVehicleUpdateVelocitySystem> <>9__201_85; //Field offset: 0x128
		public static Func<CharacterControllerAirTriggersSystem> <>9__201_88; //Field offset: 0x130
		public static Func<PredictThrowGrenadeSystem> <>9__201_94; //Field offset: 0x138
		public static Func<GrenadeBlindEffectOnCharacterSystem> <>9__201_95; //Field offset: 0x140
		public static Func<WeaponSpreadArgsSystem> <>9__201_96; //Field offset: 0x148
		public static Func<BattleCharacterStaminaClientSystem> <>9__201_99; //Field offset: 0x150
		public static Func<WeaponSpreadSystem> <>9__201_100; //Field offset: 0x158
		public static Func<WeaponRoundsSystem> <>9__201_101; //Field offset: 0x160
		public static Func<ClearBattleCharacterVehiclesInputSystem> <>9__201_103; //Field offset: 0x168

		private static <>c() { }

		public <>c() { }

		internal WeaponSpreadSystem <Initialize>b__201_100() { }

		internal WeaponRoundsSystem <Initialize>b__201_101() { }

		internal ClearBattleCharacterVehiclesInputSystem <Initialize>b__201_103() { }

		internal StopBecomeRobberSystem <Initialize>b__201_11() { }

		internal StopMeleeAttackSystem <Initialize>b__201_12() { }

		internal ClearAfterKnockoutDelaySystem <Initialize>b__201_13() { }

		internal WeaponAutoReloadSystem <Initialize>b__201_14() { }

		internal ContextMenuUseSystem <Initialize>b__201_15() { }

		internal StopFireSystem <Initialize>b__201_2() { }

		internal CarControllerClearInputSystem <Initialize>b__201_20() { }

		internal HelicopterControllerApplyHelicopterInputByPartialPredictionSystem <Initialize>b__201_26() { }

		internal SurrenderCommandSystem <Initialize>b__201_29() { }

		internal FinishAimStateSystem <Initialize>b__201_3() { }

		internal PredictVehicleEnterSystem <Initialize>b__201_33() { }

		internal VehicleLeaveRequestSystem <Initialize>b__201_34() { }

		internal StartUseItemSystem <Initialize>b__201_39() { }

		internal FinishReloadSystem <Initialize>b__201_4() { }

		internal StartThrowItemSystem <Initialize>b__201_40() { }

		internal StartInventoryUseItemSystem <Initialize>b__201_41() { }

		internal AimCooldownSystem <Initialize>b__201_42() { }

		internal StartAimStateSystem <Initialize>b__201_43() { }

		internal AimModeSystem <Initialize>b__201_44() { }

		internal ShotInterpolationSystem <Initialize>b__201_45() { }

		internal StartMeleeAttackSystem <Initialize>b__201_46() { }

		internal FireSystem <Initialize>b__201_47() { }

		internal StartBattleStanceSystem <Initialize>b__201_48() { }

		internal StartArmedSystem <Initialize>b__201_49() { }

		internal FinishUseItemSystem <Initialize>b__201_5() { }

		internal FinishBattleStanceSystem <Initialize>b__201_50() { }

		internal FinishArmedSystem <Initialize>b__201_51() { }

		internal VehicleEngineSystem <Initialize>b__201_54() { }

		internal HelicopterControllerStateSystem <Initialize>b__201_57() { }

		internal FinishThrowItemSystem <Initialize>b__201_6() { }

		internal FinishInventoryUseItemSystem <Initialize>b__201_7() { }

		internal CarControllerCombinedFrictionSystem <Initialize>b__201_73() { }

		internal CarControllerBlockedFrictionSystem <Initialize>b__201_74() { }

		internal CarControllerBurnoutFrictionSystem <Initialize>b__201_75() { }

		internal FinishQuickSlotSelectionSystem <Initialize>b__201_8() { }

		internal CharacterInsideVehicleUpdateVelocitySystem <Initialize>b__201_85() { }

		internal CharacterControllerAirTriggersSystem <Initialize>b__201_88() { }

		internal FinishArrestGettingUpSystem <Initialize>b__201_9() { }

		internal PredictThrowGrenadeSystem <Initialize>b__201_94() { }

		internal GrenadeBlindEffectOnCharacterSystem <Initialize>b__201_95() { }

		internal WeaponSpreadArgsSystem <Initialize>b__201_96() { }

		internal BattleCharacterStaminaClientSystem <Initialize>b__201_99() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass201_0
	{
		public PredictionExtraTimeModel predictionExtraTimeModel; //Field offset: 0x10
		public PhysicsSceneModel scene; //Field offset: 0x18
		public WorldEntitiesModel worldEntitiesModel; //Field offset: 0x20
		public PhysicsDebugEnabledModel physicsDebugEnabledModel; //Field offset: 0x28
		public IPhysicsDebugModel physicsDebugModel; //Field offset: 0x30
		public IDropCargoModel dropCargoModel; //Field offset: 0x38
		public float tickDeltaTime; //Field offset: 0x40
		public ISettlementHelperModel settlementHelperModel; //Field offset: 0x48
		public IPartyMemberAccessModel partyMemberAccessModel; //Field offset: 0x50
		public ICharacterSlotsModel characterSlotsModel; //Field offset: 0x58
		public IClanBattleCharacterTeamModel clanBattleCharacterTeamModel; //Field offset: 0x60
		public IWorldInterruptModel interruptModel; //Field offset: 0x68
		public PhysicsBodiesModel physicsBodiesModel; //Field offset: 0x70
		public List<CarModel> notPredictedCars; //Field offset: 0x78
		public List<HelicopterModel> notPredictedHelicopters; //Field offset: 0x80
		public IVehiclesCollisionsModel vehiclesCollisionsModel; //Field offset: 0x88
		public IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel; //Field offset: 0x90
		public WorldTickData worldTickData; //Field offset: 0x98
		public VehiclesWorldModel vehiclesWorldModel; //Field offset: 0xA0
		public IWorldWaterZonesModel worldWaterZonesModel; //Field offset: 0xA8
		public InterpolatedHitBoxes interpolatedHitBoxes; //Field offset: 0xB0
		public int snapshotsHistorySize; //Field offset: 0xB8
		public HitBoxesModel hitBoxesModel; //Field offset: 0xC0
		public LastSimulatedTickModel lastSimulatedTickModel; //Field offset: 0xC8
		public SnapshotsModel<PhysicsData> physicsSnapshots; //Field offset: 0xD0
		public RaycastModel raycastModel; //Field offset: 0xD8
		public SphereCastModel sphereCastModel; //Field offset: 0xE0

		public <>c__DisplayClass201_0() { }

		internal PredictVehicleLeaveSystem <Initialize>b__0() { }

		internal CarParkingSystem <Initialize>b__1() { }

		internal FinishEquipDelaySystem <Initialize>b__10() { }

		internal StartReloadSystem <Initialize>b__102() { }

		internal CarControllerPreparePhysicsForTickSystem <Initialize>b__16() { }

		internal HelicopterControllerPreparePhysicsForTickSystem <Initialize>b__17() { }

		internal CarControllerControlOwnerSystem <Initialize>b__18() { }

		internal HelicopterControllerControlOwnerSystem <Initialize>b__19() { }

		internal CharacterControllerWaterSystem <Initialize>b__21() { }

		internal CharacterControllerHeightAboveWaterSystem <Initialize>b__22() { }

		internal ClientCarControllerApplyCarInputByDriverSystem <Initialize>b__23() { }

		internal CarControllerApplyCarInputByPartialPredictionSystem <Initialize>b__24() { }

		internal ClientHelicopterControllerApplyHelicopterInputByDriverSystem <Initialize>b__25() { }

		internal DropCargoSystem <Initialize>b__27() { }

		internal PredictSurrenderSystem <Initialize>b__28() { }

		internal CarControllerDownForceSystem <Initialize>b__30() { }

		internal CarControllerMovementStateSystem <Initialize>b__31() { }

		internal CarSteeringSystem <Initialize>b__32() { }

		internal PredictPutCargoInInventorySystem <Initialize>b__35() { }

		internal PredictCargoProductionWorkbenchInputSystem <Initialize>b__36() { }

		internal QuickSlotAutoSelectSystem <Initialize>b__37() { }

		internal SelectQuickSlotSystem <Initialize>b__38() { }

		internal CharacterControllerStickToWaterSystem <Initialize>b__52() { }

		internal VehicleControllerDrownedPhysicsDragSystem <Initialize>b__53() { }

		internal HelicopterControllerWheelGroundCheckSystem <Initialize>b__55() { }

		internal HelicopterControllerWheelSuspensionSystem <Initialize>b__56() { }

		internal HelicopterControllerChassisSystem <Initialize>b__58() { }

		internal HelicopterControllerHandlingSystem <Initialize>b__59() { }

		internal CarControllerWheelGroundCheckSystem <Initialize>b__60() { }

		internal CarControllerStuckSurfaceSystem <Initialize>b__61() { }

		internal CarControllerWheelSuspensionSystem <Initialize>b__62() { }

		internal PhysicsDebugClientNotPredictedVehiclesSpringStateSystem <Initialize>b__63() { }

		internal CarControllerDragSystem <Initialize>b__64() { }

		internal CarControllerFlipSystem <Initialize>b__65() { }

		internal CarControllerBurnoutSystem <Initialize>b__66() { }

		internal CarControllerTransmissionSystem <Initialize>b__67() { }

		internal CarControllerWheelMovementDataSystem <Initialize>b__68() { }

		internal CarControllerWheelApplyInputSystem <Initialize>b__69() { }

		internal CarControllerWheelFrictionSlipVelocitiesSystem <Initialize>b__70() { }

		internal CarControllerWheelFrictionMaxPossibleForcesSystem <Initialize>b__71() { }

		internal CarControllerCalculateSlipParamsSystem <Initialize>b__72() { }

		internal CarControllerApplyFrictionSystem <Initialize>b__76() { }

		internal ClearVehiclesCollisionSystem <Initialize>b__77() { }

		internal ClearVehicleBreakableCollidersCollisionSystem <Initialize>b__78() { }

		internal UpdateVehicleTransformFromPhysicsSceneSystem <Initialize>b__79() { }

		internal UpdateVehicleVelocitiesFromPhysicsSceneSystem <Initialize>b__80() { }

		internal UpdateVehicleSleepFromPhysicsSceneSystem <Initialize>b__81() { }

		internal CarAnyPredictionSavePhysicsAndTickDataSystem <Initialize>b__82() { }

		internal HelicopterAnyPredictionSavePhysicsAndTickDataSystem <Initialize>b__83() { }

		internal CharacterInsideVehicleUpdateTransformSystem <Initialize>b__84() { }

		internal CharacterControllerWaterCheckByCollisionsSystem <Initialize>b__86() { }

		internal BattleCharacterDamageZoneCollisionSystem <Initialize>b__87() { }

		internal CharacterControllerStickToWaterClearSystem <Initialize>b__89() { }

		internal VehicleControllerWaterCheckByCollisionsSystem <Initialize>b__90() { }

		internal ClearInterpolatedHitBoxesSystem <Initialize>b__91() { }

		internal CollectHitBoxesInterpolateTimesSystem <Initialize>b__92() { }

		internal ClientInterpolateHitBoxesSystem <Initialize>b__93() { }

		internal ShotArgsSystem <Initialize>b__97() { }

		internal PredictShotSystem <Initialize>b__98() { }

	}

	private readonly List<IUpdateSystem> _systems; //Field offset: 0x10
	private WarpPhysicsScenePositionSystem _warpPhysicsScenePositionSystem; //Field offset: 0x18
	private UpdateRigidBodyEnabledSystem _updateRigidBodyEnabledSystem; //Field offset: 0x20
	private StopFireSystem _stopFireSystem; //Field offset: 0x28
	private FinishAimStateSystem _finishAimStateSystem; //Field offset: 0x30
	private FinishReloadSystem _finishReloadSystem; //Field offset: 0x38
	private StopSprintTransitionSystem _stopSprintTransitionSystem; //Field offset: 0x40
	private StopCrouchTransitionSystem _stopCrouchTransitionSystem; //Field offset: 0x48
	private FinishUseItemSystem _finishUseItemSystem; //Field offset: 0x50
	private FinishQuickSlotSelectionSystem _finishQuickSlotSelectionSystem; //Field offset: 0x58
	private FinishEmotionSystem _finishEmotionSystem; //Field offset: 0x60
	private QuickSlotAutoSelectSystem _quickSlotAutoSelectSystem; //Field offset: 0x68
	private WeaponAutoReloadSystem _weaponAutoReloadSystem; //Field offset: 0x70
	private ContextMenuUseSystem _contextMenuUseSystem; //Field offset: 0x78
	private CharacterControllerStateInAirSystem _characterControllerStateInAirSystem; //Field offset: 0x80
	private CharacterControllerGroundAndWaterCheckBySphereCastSystem _characterControllerGroundAndWaterCheckBySphereCastSystem; //Field offset: 0x88
	private CharacterControllerStateByGroundAndWaterSystem _characterControllerStateByGroundAndWaterSystem; //Field offset: 0x90
	private ApplyInputSystem _applyInputSystem; //Field offset: 0x98
	private UseEntityRequestHandleSystem _useEntityRequestHandleSystem; //Field offset: 0xA0
	private PredictVehicleEnterSystem _vehicleEnterSystem; //Field offset: 0xA8
	private VehicleLeaveRequestSystem _vehicleLeaveRequestSystem; //Field offset: 0xB0
	private CarParkingSystem _carParkingSystem; //Field offset: 0xB8
	private StartEmotionSystem _startEmotionSystem; //Field offset: 0xC0
	private CharacterControllerStartJumpSystem _characterControllerStartJumpSystem; //Field offset: 0xC8
	private CharacterControllerMovementTypeSystem _characterControllerMovementTypeSystem; //Field offset: 0xD0
	private StartUseItemSystem _startUseItemSystem; //Field offset: 0xD8
	private StartAimStateSystem _startAimStateSystem; //Field offset: 0xE0
	private CrouchSystem _crouchSystem; //Field offset: 0xE8
	private SelectQuickSlotSystem _selectQuickSlotSystem; //Field offset: 0xF0
	private ShotInterpolationSystem _shotInterpolationSystem; //Field offset: 0xF8
	private LookDirectionSystem _lookDirectionSystem; //Field offset: 0x100
	private FireSystem _fireSystem; //Field offset: 0x108
	private CharacterControllerInputSystem _characterControllerInputSystem; //Field offset: 0x110
	private MoveDirectionSystem _moveDirectionSystem; //Field offset: 0x118
	private StopSprintSystem _stopSprintSystem; //Field offset: 0x120
	private SprintSystem _sprintSystem; //Field offset: 0x128
	private AdaptMoveInputToSprintSystem _adaptMoveInputToSprintSystem; //Field offset: 0x130
	private CharacterControllerInputVelocitySystem _characterControllerInputVelocitySystem; //Field offset: 0x138
	private CharacterControllerExtraVerticalVelocitySystem _characterControllerExtraVerticalVelocitySystem; //Field offset: 0x140
	private CharacterControllerExtraHorizontalVelocitySystem _characterControllerExtraHorizontalVelocitySystem; //Field offset: 0x148
	private CharacterControllerColliderSystem _characterControllerColliderSystem; //Field offset: 0x150
	private CharacterControllerApplyVelocitySystem _characterControllerApplyVelocitySystem; //Field offset: 0x158
	private CharacterControllerStickToGroundSystem _characterControllerStickToGroundSystem; //Field offset: 0x160
	private CharacterControllerForwardMovementSystem _characterControllerForwardMovementSystem; //Field offset: 0x168
	private PhysicsSceneTickPrepareSystem _physicsSceneTickPrepareSystem; //Field offset: 0x170
	private PhysicsSceneTickContactsUpdateSystem _physicsSceneTickContactsUpdateSystem; //Field offset: 0x178
	private PhysicsSceneTickContactsSolveSystem _physicsSceneTickContactsSolveSystem; //Field offset: 0x180
	private BattleCharactersPhysicsContactEventsSystem _battleCharactersPhysicsContactEventsSystem; //Field offset: 0x188
	private PrepareMovedEntitiesSystem _prepareMovedEntitiesSystem; //Field offset: 0x190
	private UpdatePhysicsScenePositionSystem _updatePhysicsScenePositionSystem; //Field offset: 0x198
	private UpdatePhysicsSceneVelocitySystem _updatePhysicsSceneVelocitySystem; //Field offset: 0x1A0
	private CharacterControllerAirObstaclesSystem _characterControllerAirObstaclesSystem; //Field offset: 0x1A8
	private CharacterControllerStuckInFallingSystem _characterControllerStuckInFallingSystem; //Field offset: 0x1B0
	private CharacterControllerStickToGroundClearSystem _characterControllerStickToGroundClearSystem; //Field offset: 0x1B8
	private CharacterControllerForwardMovementClearSystem _characterControllerForwardMovementClearSystem; //Field offset: 0x1C0
	private TurningSystem _turningSystem; //Field offset: 0x1C8
	private RotationPitchSystem _rotationPitchSystem; //Field offset: 0x1D0
	private RotationYawSystem _rotationYawSystem; //Field offset: 0x1D8
	private WeaponSpreadArgsSystem _weaponSpreadArgsSystem; //Field offset: 0x1E0
	private ShotArgsSystem _shotArgsSystem; //Field offset: 0x1E8
	private PredictShotSystem _shotSystem; //Field offset: 0x1F0
	private WeaponSpreadSystem _weaponSpreadSystem; //Field offset: 0x1F8
	private WeaponRoundsSystem _weaponRoundsSystem; //Field offset: 0x200
	private StartReloadSystem _startReloadSystem; //Field offset: 0x208
	private ClearMoveInputSystem _clearMoveInputSystem; //Field offset: 0x210
	private ClearLookDirectionInputSystem _clearLookDirectionInputSystem; //Field offset: 0x218
	private ClearEventsSystem _clearEventsSystem; //Field offset: 0x220
	private ClearInputSystem _clearInputSystem; //Field offset: 0x228
	private ClearBattleCharacterVehiclesInputSystem _clearBattleCharacterVehiclesInputSystem; //Field offset: 0x230
	private UpdateVehicleTransformFromPhysicsSceneSystem _updateVehicleTransformFromPhysicsSceneSystem; //Field offset: 0x238
	private UpdateVehicleVelocitiesFromPhysicsSceneSystem _updateVehicleVelocitiesFromPhysicsSceneSystem; //Field offset: 0x240
	private UpdateVehicleSleepFromPhysicsSceneSystem _updateVehicleSleepFromPhysicsSceneSystem; //Field offset: 0x248
	private CarSteeringSystem _carSteeringSystem; //Field offset: 0x250
	private CharacterInsideVehicleUpdateTransformSystem _characterInsideVehicleUpdateTransformSystem; //Field offset: 0x258
	private CharacterInsideVehicleUpdateVelocitySystem _characterInsideVehicleUpdateVelocitySystem; //Field offset: 0x260
	private StartBattleStanceSystem _startBattleStanceSystem; //Field offset: 0x268
	private StartArmedSystem _startArmedSystem; //Field offset: 0x270
	private FinishBattleStanceSystem _finishBattleStanceSystem; //Field offset: 0x278
	private FinishArmedSystem _finishArmedSystem; //Field offset: 0x280
	private FinishInventoryUseItemSystem _finishInventoryUseItemSystem; //Field offset: 0x288
	private StartInventoryUseItemSystem _startInventoryUseItemSystem; //Field offset: 0x290
	private CarControllerFlipSystem _carControllerFlipSystem; //Field offset: 0x298
	private CarControllerWheelGroundCheckSystem _carControllerWheelGroundCheckSystem; //Field offset: 0x2A0
	private CarControllerWheelMovementDataSystem _carControllerWheelMovementDataSystem; //Field offset: 0x2A8
	private CarControllerWheelSuspensionSystem _carControllerWheelSuspensionSystem; //Field offset: 0x2B0
	private CarControllerWheelApplyInputSystem _carControllerWheelApplyInputSystem; //Field offset: 0x2B8
	private CarControllerWheelFrictionSlipVelocitiesSystem _carControllerWheelFrictionSlipVelocitiesSystem; //Field offset: 0x2C0
	private CarControllerWheelFrictionMaxPossibleForcesSystem _carControllerWheelFrictionMaxPossibleForcesSystem; //Field offset: 0x2C8
	private VehicleControllerSuspensionLimitAddConstraintSystem _vehicleControllerSuspensionLimitAddConstraintSystem; //Field offset: 0x2D0
	private VehicleControllerSuspensionLimitClearConstraintSystem _vehicleControllerSuspensionLimitClearConstraintSystem; //Field offset: 0x2D8
	private CarControllerControlOwnerSystem _carControllerControlOwnerSystem; //Field offset: 0x2E0
	private HelicopterControllerControlOwnerSystem _helicopterControllerControlOwnerSystem; //Field offset: 0x2E8
	private CarControllerClearInputSystem _carControllerClearInputSystem; //Field offset: 0x2F0
	private CarControllerApplyCarInputByDriverSystem _carControllerApplyCarInputByDriverSystem; //Field offset: 0x2F8
	private CarControllerMovementStateSystem _carControllerMovementStateSystem; //Field offset: 0x300
	private CarControllerCalculateSlipParamsSystem _carControllerCalculateSlipParamsSystem; //Field offset: 0x308
	private CarControllerCombinedFrictionSystem _carControllerCombinedFrictionSystem; //Field offset: 0x310
	private CarControllerBlockedFrictionSystem _carControllerBlockedFrictionSystem; //Field offset: 0x318
	private CarControllerBurnoutFrictionSystem _carControllerBurnoutFrictionSystem; //Field offset: 0x320
	private CarControllerApplyFrictionSystem _carControllerApplyFrictionSystem; //Field offset: 0x328
	private PredictVehicleLeaveSystem _vehicleLeaveSystem; //Field offset: 0x330
	private PhysicsGravitySystem _physicsGravitySystem; //Field offset: 0x338
	private CarControllerDragSystem _carControllerDragSystem; //Field offset: 0x340
	private CarControllerDownForceSystem _carControllerDownForceSystem; //Field offset: 0x348
	private PredictSurrenderSystem _surrenderSystem; //Field offset: 0x350
	private SurrenderCommandSystem _surrenderCommandSystem; //Field offset: 0x358
	private FinishArrestGettingUpSystem _finishArrestGettingUpSystem; //Field offset: 0x360
	private SubstepSystem _physicsSubstepSystem; //Field offset: 0x368
	private PhysicsSceneClearContactEventsSystem _physicsSceneClearContactEventsSystem; //Field offset: 0x370
	private PhysicsScenePrepareClientSystem _physicsScenePrepareClientSystem; //Field offset: 0x378
	private PhysicsEntitySubStepSnapshotsClearSystem _physicsEntitySubStepSnapshotsClearSystem; //Field offset: 0x380
	private PhysicsEntitySubStepSnapshotsAfterSubTickSystem _physicsEntitySubStepSnapshotsAfterSubTickSystem; //Field offset: 0x388
	private PhysicsEntitySubStepSnapshotsBeforeSubTickSystem _physicsEntitySubStepSnapshotsBeforeSubTickSystem; //Field offset: 0x390
	private StopBecomeRobberSystem _stopBecomeRobberSystem; //Field offset: 0x398
	private AimCooldownSystem _aimCooldownSystem; //Field offset: 0x3A0
	private ClearInterpolatedHitBoxesSystem _clearInterpolatedHitBoxesSystem; //Field offset: 0x3A8
	private CollectHitBoxesInterpolateTimesSystem _collectHitBoxesInterpolateTimesSystem; //Field offset: 0x3B0
	private InterpolateHitBoxesSystem _interpolateHitBoxesSystem; //Field offset: 0x3B8
	private StartMeleeAttackSystem _startMeleeAttackSystem; //Field offset: 0x3C0
	private StopMeleeAttackSystem _stopMeleeAttackSystem; //Field offset: 0x3C8
	private InteractSystem _interactSystem; //Field offset: 0x3D0
	private StopInteractSystem _stopInteractSystem; //Field offset: 0x3D8
	private PhysicsDebugCollectClientNotPredictedEntitiesSystem _physicsDebugCollectClientNotPredictedEntitiesSystem; //Field offset: 0x3E0
	private PhysicsDebugStartNewTickSystem _physicsDebugStartNewTickSystem; //Field offset: 0x3E8
	private PhysicsDebugClientNotPredictedVehiclesSpringStateSystem _physicsDebugClientNotPredictedVehiclesSpringStateSystem; //Field offset: 0x3F0
	private PhysicsDebugStartNewSubTickSystem _physicsDebugStartNewSubTickSystem; //Field offset: 0x3F8
	private PhysicsDebugCollectSubTickTransformSystem _physicsDebugCollectSubTickTransformSystem; //Field offset: 0x400
	private PhysicsDebugClientNotPredictedCollectSubTickTransformSystem _physicsDebugClientNotPredictedCollectSubTickTransformSystem; //Field offset: 0x408
	private CarControllerTransmissionSystem _carControllerTransmissionSystem; //Field offset: 0x410
	private CarVsCarCollisionClientSystem _carVsCarCollisionSystem; //Field offset: 0x418
	private ClearAfterKnockoutDelaySystem _clearAfterKnockoutDelaySystem; //Field offset: 0x420
	private CarAnyPredictionUpdatePhysicsAndTickDataSystem _carAnyPredictionUpdatePhysicsAndTickDataSystem; //Field offset: 0x428
	private CarAnyPredictionSavePhysicsAndTickDataSystem _carAnyPredictionSavePhysicsAndTickDataSystem; //Field offset: 0x430
	private HelicopterAnyPredictionUpdatePhysicsAndTickDataSystem _helicopterAnyPredictionUpdatePhysicsAndTickDataSystem; //Field offset: 0x438
	private HelicopterAnyPredictionSavePhysicsAndTickDataSystem _helicopterAnyPredictionSavePhysicsAndTickDataSystem; //Field offset: 0x440
	private CarControllerPreparePhysicsForTickSystem _carControllerPreparePhysicsForTickSystem; //Field offset: 0x448
	private CarControllerPreparePhysicsForSubTickSystem _carControllerPreparePhysicsForSubTickSystem; //Field offset: 0x450
	private CarControllerApplyCarInputByPartialPredictionSystem _carControllerApplyCarInputByPartialPredictionSystem; //Field offset: 0x458
	private PhysicsDebugEntitiesTickInitializeSystem _physicsDebugEntitiesTickInitializeSystem; //Field offset: 0x460
	private StartColliderBreakingSystem _startColliderBreakingSystem; //Field offset: 0x468
	private FinishColliderBreakingSystem _finishColliderBreakingSystem; //Field offset: 0x470
	private RegisterSpecialCollisionsSystem _registerSpecialCollisionsSystem; //Field offset: 0x478
	private VehicleVsCharacterCollisionSystem _vehicleVsCharacterCollisionSystem; //Field offset: 0x480
	private PredictKnockdownSystem _predictKnockdownSystem; //Field offset: 0x488
	private CharacterControllerImpulseVelocitySystem _characterControllerImpulseVelocitySystem; //Field offset: 0x490
	private DropCargoSystem _dropCargoSystem; //Field offset: 0x498
	private CarControllerStuckSurfaceSystem _carControllerStuckSurfaceSystem; //Field offset: 0x4A0
	private CharacterControllerVerticalExtraVelocityChangedSystem _characterControllerVerticalExtraVelocityChangedSystem; //Field offset: 0x4A8
	private FallDamageTrackSystem _fallDamageTrackSystem; //Field offset: 0x4B0
	private ClearCrouchStandUpCheckResultsSystem _clearCrouchStandUpCheckResultsSystem; //Field offset: 0x4B8
	private HelicopterControllerApplyHelicopterInputByDriverSystem _helicopterControllerApplyHelicopterInputByDriverSystem; //Field offset: 0x4C0
	private HelicopterControllerApplyHelicopterInputByPartialPredictionSystem _helicopterControllerApplyHelicopterInputByPartialPredictionSystem; //Field offset: 0x4C8
	private VehicleEngineSystem _vehicleEngineSystem; //Field offset: 0x4D0
	private HelicopterControllerPreparePhysicsForTickSystem _helicopterControllerPreparePhysicsForTickSystem; //Field offset: 0x4D8
	private HelicopterControllerHandlingSystem _helicopterControllerHandlingSystem; //Field offset: 0x4E0
	private HelicopterControllerWheelGroundCheckSystem _helicopterControllerWheelGroundCheckSystem; //Field offset: 0x4E8
	private HelicopterControllerPreparePhysicsForSubTickSystem _helicopterControllerPreparePhysicsForSubTickSystem; //Field offset: 0x4F0
	private HelicopterControllerWheelSuspensionSystem _helicopterControllerWheelSuspensionSystem; //Field offset: 0x4F8
	private HelicopterControllerChassisSystem _helicopterControllerChassisSystem; //Field offset: 0x500
	private HelicopterControllerStateSystem _helicopterControllerStateSystem; //Field offset: 0x508
	private PredictThrowGrenadeSystem _throwGrenadeSystem; //Field offset: 0x510
	private GrenadeBlindEffectOnCharacterSystem _grenadeBlindEffectOnCharacterSystem; //Field offset: 0x518
	private PredictPutCargoInInventorySystem _putCargoInInventorySystem; //Field offset: 0x520
	private FinishThrowItemSystem _finishThrowItemSystem; //Field offset: 0x528
	private StartThrowItemSystem _startThrowItemSystem; //Field offset: 0x530
	private ClearVehiclesCollisionSystem _clearVehiclesCollisionSystem; //Field offset: 0x538
	private ClearVehicleBreakableCollidersCollisionSystem _clearVehicleCollisionsWithBreakableCollidersSystem; //Field offset: 0x540
	private CollectVehiclesCollisionsSystem _collectVehiclesCollisionsSystem; //Field offset: 0x548
	private CollectVehicleCollisionsWithBreakableCollidersSystem _collectVehicleCollisionsWithBreakableCollidersSystem; //Field offset: 0x550
	private AimModeSystem _aimModeSystem; //Field offset: 0x558
	private CharacterControllerPhysicsPredictionSystem _characterControllerPhysicsPredictionSystem; //Field offset: 0x560
	private CarControllerBurnoutSystem _carControllerBurnoutSystem; //Field offset: 0x568
	private KinematicObjectObstacleSystem _kinematicObjectObstacleSystem; //Field offset: 0x570
	private CharacterControllerWaterCheckByCollisionsSystem _characterControllerWaterCheckByCollisionsSystem; //Field offset: 0x578
	private BattleCharacterDamageZoneCollisionSystem _battleCharacterDamageZoneCollisionSystem; //Field offset: 0x580
	private CharacterControllerAirTriggersSystem _characterControllerAirTriggersSystem; //Field offset: 0x588
	private CharacterControllerWaterSystem _characterControllerWaterSystem; //Field offset: 0x590
	private CharacterControllerHeightAboveWaterSystem _characterControllerHeightAboveWaterSystem; //Field offset: 0x598
	private VehicleControllerDrownedPhysicsDragSystem _vehicleControllerDrownedPhysicsDragSystem; //Field offset: 0x5A0
	private VehicleControllerWaterCheckByCollisionsSystem _vehicleControllerWaterCheckByCollisionsSystem; //Field offset: 0x5A8
	private CharacterControllerStickToWaterSystem _characterControllerStickToWaterSystem; //Field offset: 0x5B0
	private CharacterControllerStickToWaterClearSystem _characterControllerStickToWaterClearSystem; //Field offset: 0x5B8
	private BattleCharacterInterruptionsByCharacterControllerSystem _battleCharacterInterruptionsByCharacterControllerSystem; //Field offset: 0x5C0
	private BattleCharacterStaminaSystem _battleCharacterStaminaSystem; //Field offset: 0x5C8
	private LeftShoulderViewSystem _leftShoulderViewSystem; //Field offset: 0x5D0
	private FinishEquipDelaySystem _finishEquipDelaySystem; //Field offset: 0x5D8
	private PredictCargoProductionWorkbenchInputSystem _cargoProductionWorkbenchInputSystem; //Field offset: 0x5E0
	private StartProlongedInteractionSystem _startProlongedInteractionSystem; //Field offset: 0x5E8
	private PredictFinishProlongedInteractionSystem _finishProlongedInteractionSystem; //Field offset: 0x5F0

	public PredictableWorld() { }

	public override void AddBattleCharacter(int id, BattleCharacterModel model) { }

	public override void AddBattleCharacterWithPhysicsPrediction(int id, BattleCharacterModel model) { }

	public override void AddCar(int id, CarModel model) { }

	public override void AddCarWithPartialPrediction(int id, CarModel model) { }

	public override void AddHelicopter(int id, HelicopterModel model) { }

	public override void AddHelicopterWithPartialPrediction(int id, HelicopterModel model) { }

	private static void AddProlongedModel(IList<T> list, bool condition, Func<T> build) { }

	private T AddSystem(T system) { }

	private T AddSystem(bool condition, Func<T> build) { }

	public override void Initialize(BattleModeDescription battleMode, int tickPeriod, PhysicsSceneModel scene, HitBoxesModel hitBoxesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, ContentCacheModel contentCacheModel, int snapshotsHistorySize, LastSimulatedTickModel lastSimulatedTickModel, LocationDescription locationDescription, PredictionExtraTimeModel predictionExtraTimeModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, ISettlementHelperModel settlementHelperModel, SettlementModel settlementModel, IPartyMemberAccessModel partyMemberAccessModel, SettlementBonusModel settlementBonusModel, IVehiclesCollisionsModel vehiclesCollisionsModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, IWorldWaterZonesModel worldWaterZonesModel, IBroadPhaseCallback physicsBroadPhaseCallback, INarrowPhaseCallback physicsNarrowPhaseCallback, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers) { }

	public override void RemoveBattleCharacter(int id) { }

	public override void RemoveBattleCharacterWithPhysicsPrediction(int id) { }

	public override void RemoveCar(int id) { }

	public override void RemoveCarWithPartialPrediction(int id) { }

	public override void RemoveHelicopter(int id) { }

	public override void RemoveHelicopterWithPartialPrediction(int id) { }

	public override void Tick(ITick tick) { }

}

