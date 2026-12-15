namespace Game.Battle;

public class BattleUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass126_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public BattleUpdater <>4__this; //Field offset: 0x18
		public IRoomConnections roomConnections; //Field offset: 0x20

		public <>c__DisplayClass126_0() { }

		internal void <.ctor>b__5() { }

		internal void <.ctor>b__6(IMessage message) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass126_1
	{
		private sealed class <<-ctor>g__GetBattleCharacters|3>d : IEnumerable<BattleCharacterModel>, IEnumerable, IEnumerator<BattleCharacterModel>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private BattleCharacterModel <>2__current; //Field offset: 0x18
			private int <>l__initialThreadId; //Field offset: 0x20
			public <>c__DisplayClass126_1 <>4__this; //Field offset: 0x28
			private Enumerator<Int32, IEntityModel> <>7__wrap1; //Field offset: 0x30

			private override BattleCharacterModel System.Collections.Generic.IEnumerator<Models.Models.BattleCharacter.BattleCharacterModel>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 5
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 5
			}

			[DebuggerHidden]
			public <<-ctor>g__GetBattleCharacters|3>d(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override IEnumerator<BattleCharacterModel> System.Collections.Generic.IEnumerable<Models.Models.BattleCharacter.BattleCharacterModel>.GetEnumerator() { }

			[DebuggerHidden]
			private override BattleCharacterModel System.Collections.Generic.IEnumerator<Models.Models.BattleCharacter.BattleCharacterModel>.get_Current() { }

			[DebuggerHidden]
			private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		public ContentCacheModel contentCache; //Field offset: 0x10
		public IBattleEntitiesModel battleEntitiesModel; //Field offset: 0x18
		public int playerEntityId; //Field offset: 0x20
		public BattleModel battleModel; //Field offset: 0x28
		public Func<Boolean> popUpPresentationActive; //Field offset: 0x30
		public <>c__DisplayClass126_0 CS$<>8__locals1; //Field offset: 0x38

		public <>c__DisplayClass126_1() { }

		internal void <.ctor>b__0() { }

		internal SkinCenterModel <.ctor>b__1() { }

		internal PhysicsBodyId <.ctor>b__2() { }

		internal PhysicsBodyId <.ctor>b__4() { }

		internal bool <.ctor>b__7() { }

		internal void <.ctor>b__8() { }

		[IteratorStateMachine(typeof(<<-ctor>g__GetBattleCharacters|3>d))]
		internal IEnumerable<BattleCharacterModel> <.ctor>g__GetBattleCharacters|3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass126_2
	{
		public IDisposableContent<BattleUiNoScaleView> noScaleViewDisposable; //Field offset: 0x10
		public IDisposableContent<TouchUiView> viewDisposable; //Field offset: 0x18
		public IDisposableContent<TopBattleUIView> topViewDisposable; //Field offset: 0x20

		public <>c__DisplayClass126_2() { }

		internal void <.ctor>b__9() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass126_3
	{
		public IDisposableContent<BattleUiNoScaleView> noScaleViewDisposable; //Field offset: 0x10
		public IDisposableContent<KeyboardUiView> viewDisposable; //Field offset: 0x18
		public IDisposableContent<TopBattleUIView> topViewDisposable; //Field offset: 0x20
		public <>c__DisplayClass126_1 CS$<>8__locals2; //Field offset: 0x28

		public <>c__DisplayClass126_3() { }

		internal void <.ctor>b__10() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass127_0
	{
		public ContentCacheModel contentCacheModel; //Field offset: 0x10
		public LocationDescription location; //Field offset: 0x18
		public Action<PhysicsData> <>9__0; //Field offset: 0x20
		public Action<LocationRandomStaticGeometryDescription> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass127_0() { }

		internal void <LoadServerContent>b__0(PhysicsData content) { }

		internal void <LoadServerContent>b__1(LocationRandomStaticGeometryDescription content) { }

	}

	private readonly BattleScreenView _view; //Field offset: 0x10
	private readonly InputHandlersManager _inputs; //Field offset: 0x18
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x20
	private readonly IRoomConnection _roomConnection; //Field offset: 0x28
	private readonly IUpdatedEntitiesModel _updatedEntitiesModel; //Field offset: 0x30
	private readonly IBattleInputDataModel _battleInputDataModel; //Field offset: 0x38
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x40
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x48
	private readonly HitBoxesModel _playerDebugHitBoxesModel; //Field offset: 0x50
	private readonly List<ClientNotification> _clientNotifications; //Field offset: 0x58
	private readonly LastSimulatedTickModel _lastSimulatedTickModel; //Field offset: 0x60
	private readonly DataTickModel _dataTickModel; //Field offset: 0x68
	private readonly IUpdater _targetUpdater; //Field offset: 0x70
	private readonly IUpdater _inVehicleTargetUpdater; //Field offset: 0x78
	private readonly ITimeUpdater _timeUpdater; //Field offset: 0x80
	private readonly IUpdater _battleEntitiesModelUpdater; //Field offset: 0x88
	private readonly IUpdater _battleEntitiesUpdater; //Field offset: 0x90
	private readonly IUpdater _battleNoneBuildingNpcsUpdater; //Field offset: 0x98
	private readonly IUpdater _simulatedEntitiesDataUpdater; //Field offset: 0xA0
	private readonly IUpdater _physicsSceneEntitiesUpdater; //Field offset: 0xA8
	private readonly IUpdater _copSalaryIconUpdater; //Field offset: 0xB0
	private readonly IUpdater _copSalaryOpenRewardWindowUpdater; //Field offset: 0xB8
	private readonly Dictionary<Int32, IUpdater> _entitiesModelsUpdaters; //Field offset: 0xC0
	private readonly Dictionary<Int32, IUpdater> _entitiesViewsUpdaters; //Field offset: 0xC8
	private readonly Dictionary<Int32, IStoppedUpdater> _entitiesViewsStoppedUpdaters; //Field offset: 0xD0
	private readonly Dictionary<Int32, IData> _simulatedModels; //Field offset: 0xD8
	private readonly BattleModel _battleModel; //Field offset: 0xE0
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0xE8
	private readonly IUpdater _battleCharacterControllerColliderUpdater; //Field offset: 0xF0
	private readonly IUpdater _battleCharacterControllerRigidBodyEnabledUpdater; //Field offset: 0xF8
	private readonly IUpdater _deadReckoningTimelineUpdater; //Field offset: 0x100
	private readonly IUpdater _disconnectionInfoUpdater; //Field offset: 0x108
	private readonly IUpdater _battlePlayerUpdater; //Field offset: 0x110
	private readonly ISendAckSnapshotUpdater _sendAckSnapshotUpdater; //Field offset: 0x118
	private readonly IUpdater _battleLocationEnvironmentUpdater; //Field offset: 0x120
	private readonly IUpdater _battleCameraUpdater; //Field offset: 0x128
	private readonly IUpdater _locationBreakableEffectsViewUpdater; //Field offset: 0x130
	private readonly IUpdater _battleUiUpdater; //Field offset: 0x138
	private readonly IUpdater _spawnCarUpdater; //Field offset: 0x140
	private readonly IUpdater _spawnHelicopterUpdater; //Field offset: 0x148
	private readonly IUpdater _uiViewUpdater; //Field offset: 0x150
	private readonly IUpdater _battlePredictionEntitiesUpdater; //Field offset: 0x158
	private readonly IUpdater _helicopterStatsUpdater; //Field offset: 0x160
	private readonly IUpdater _vehicleStatsUpdater; //Field offset: 0x168
	private readonly GlobalModel _globalModel; //Field offset: 0x170
	private readonly StartGameModel _startGameModel; //Field offset: 0x178
	private readonly BattleScreenFactory _battleScreenFactory; //Field offset: 0x180
	private readonly IUpdater _clientNotificationsUpdater; //Field offset: 0x188
	private readonly IUpdater _settlementNotificationsUpdater; //Field offset: 0x190
	private readonly IUpdater _confiscationCountdownUpdater; //Field offset: 0x198
	private readonly IUpdater _battlePassContentLoadingUpdater; //Field offset: 0x1A0
	private readonly IUpdater _loadingModelUpdater; //Field offset: 0x1A8
	private readonly IUpdater _networkStatusUpdater; //Field offset: 0x1B0
	private readonly IUpdater _battleNetworkQualityAnalyticsUpdater; //Field offset: 0x1B8
	private readonly IUpdater _battleAimTargetUpdater; //Field offset: 0x1C0
	private readonly IUpdater _shotBlockedUpdater; //Field offset: 0x1C8
	private readonly IUpdater _regionUserNotificationUpdater; //Field offset: 0x1D0
	private readonly IUpdater _regionUserReliableNotificationsUpdater; //Field offset: 0x1D8
	private readonly IUpdater _battleCinematicUpdater; //Field offset: 0x1E0
	private readonly IUpdater _vehiclesSearchCollisionPointsUpdater; //Field offset: 0x1E8
	private readonly IUpdater _characterHideObjectAnimationUpdater; //Field offset: 0x1F0
	private readonly IUpdater _carSettingsCheatUpdater; //Field offset: 0x1F8
	private readonly IUpdater _helicopterSettingsCheatUpdater; //Field offset: 0x200
	private readonly IUpdater _battlePartyUpdater; //Field offset: 0x208
	private readonly IUpdater _partyBuffModelUpdater; //Field offset: 0x210
	private readonly IUpdater _windowViewsUpdater; //Field offset: 0x218
	private readonly IUpdater _switchSoundStateUpdater; //Field offset: 0x220
	private readonly IUpdater _disableBattleCameraUpdater; //Field offset: 0x228
	private readonly IUpdater _battleTextureQualityUpdater; //Field offset: 0x230
	private readonly IUpdater _uiCameraRenderTypeViewUpdater; //Field offset: 0x238
	private readonly IUpdater _battleDataCacheUpdater; //Field offset: 0x240
	private readonly IUpdater _bollardActiveUpdater; //Field offset: 0x248
	private readonly PhysicsSceneInitializeModel _physicsSceneInitializeModel; //Field offset: 0x250
	private readonly IUpdater _battleDataModelUpdater; //Field offset: 0x258
	private readonly IUpdater _charactersInVehiclesModelUpdater; //Field offset: 0x260
	private readonly IUpdater _inventoryReopenUpdater; //Field offset: 0x268
	private readonly IUpdater _minimapRendererFeatureUpdater; //Field offset: 0x270
	private readonly IUpdater _locationPlotsGenerationUpdater; //Field offset: 0x278
	private readonly IUpdater _clanBattleUpdater; //Field offset: 0x280
	private readonly IUpdater _grenadeTrajectoryUpdater; //Field offset: 0x288
	private readonly IUpdater _grenadePathViewUpdater; //Field offset: 0x290
	private readonly IUpdater _grenadePathHitPreviewUpdater; //Field offset: 0x298
	private readonly IClientUpdater _locationPlotSpotsUpdater; //Field offset: 0x2A0
	private readonly IUpdater _batttleEntitiesViewUpdaters; //Field offset: 0x2A8
	private readonly IUpdater _battleObserverUpdater; //Field offset: 0x2B0
	private readonly IUpdater _subscribeRealmInfoUpdater; //Field offset: 0x2B8
	private readonly IUpdater _mailboxModelUpdater; //Field offset: 0x2C0
	private readonly IUpdater _mailIndicationModelUpdater; //Field offset: 0x2C8
	private readonly IUpdater _paymentsDeliveryUpdater; //Field offset: 0x2D0
	private readonly IUpdater _teleportRotationUpdater; //Field offset: 0x2D8
	private readonly IUpdater _lodControllerModelUpdater; //Field offset: 0x2E0
	private readonly IUpdater _lodControllerViewUpdater; //Field offset: 0x2E8
	private readonly IUpdater _burnoutSmokeVfxUpdater; //Field offset: 0x2F0
	private readonly IUpdater _uiVisibleCheatUpdater; //Field offset: 0x2F8
	private readonly Dictionary<Int32, IClientUpdater> _plotColliderUpdaters; //Field offset: 0x300
	private readonly Action<BattleModel> _registerBattleModelForTesters; //Field offset: 0x308
	private readonly GameConfig _gameConfig; //Field offset: 0x310
	private readonly IUpdater _chatRestrictionUpdater; //Field offset: 0x318
	private readonly IUpdater _locationChatInputUpdater; //Field offset: 0x320
	private readonly IUpdater _locationChatModelUpdater; //Field offset: 0x328
	private readonly IUpdater _constraintSolverUpdater; //Field offset: 0x330
	private readonly IUpdater _clearNotificationUpdater; //Field offset: 0x338
	private readonly IUpdater _chatNewMessageSoundUpdater; //Field offset: 0x340
	private readonly IUpdater _battleEventsDuplicateInGeneralChatUpdater; //Field offset: 0x348
	private readonly IUpdater _clanLogsDuplicateInGeneralChatUpdater; //Field offset: 0x350
	private readonly IUpdater _partyLogsDuplicateInGeneralChatUpdater; //Field offset: 0x358
	private readonly IUpdater _systemLogsDuplicateInGeneralChatUpdater; //Field offset: 0x360
	private readonly IUpdater _prisonUpdater; //Field offset: 0x368
	private readonly IUpdater _tutorialUpdater; //Field offset: 0x370
	private readonly IUpdater _leaveOnAfkUpdater; //Field offset: 0x378
	private readonly IUpdater _codexUpdater; //Field offset: 0x380
	private readonly IUpdater _locationEventsUpdater; //Field offset: 0x388
	private readonly IUpdater[] _locationSoundsUpdater; //Field offset: 0x390
	private readonly UpdateCharactersRuntimeModelsUpdater _updateCharactersRuntimeModelsUpdater; //Field offset: 0x398
	private readonly UpdateSimulatedCharactersRuntimeModelsUpdater _updateSimulatedCharactersRuntimeModelsUpdater; //Field offset: 0x3A0
	private readonly UpdateVehiclesRuntimeModelsUpdater _updateVehiclesRuntimeModelsUpdater; //Field offset: 0x3A8
	private readonly IUpdater _dialogInteractionInstaller; //Field offset: 0x3B0
	private readonly IUpdater _sqrDistanceUpdater; //Field offset: 0x3B8
	private readonly IUpdater _voiceChatUpdater; //Field offset: 0x3C0
	private readonly IUpdater _antiCheatUpdater; //Field offset: 0x3C8
	private readonly IUpdater _locationIntroUpdater; //Field offset: 0x3D0
	private readonly IUpdater _logUpdater; //Field offset: 0x3D8
	private readonly IUpdater _localizedSoundBankUpdater; //Field offset: 0x3E0
	private readonly IUpdater _streamerModeUpdater; //Field offset: 0x3E8
	private readonly ClanBattleLootObjectUpdater _clanBattleLootObjectUpdater; //Field offset: 0x3F0
	private bool _isBattleInputDisabled; //Field offset: 0x3F8

	public BattleUpdater(INow now, GlobalModel globalModel, StartGameModel startGameModel, IRoomConnections roomConnections, IRegisterDisposable registerDisposable, GameObject mainEventObject, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, InputActions inputActions, InputHandlersManager inputs, RoomConnectionInfo battleConnectionInfo, NetworkStatusModel networkStatusModel, IScreenModel reconnectScreenModel, UiContainersView uiContainersView, Action<BattleModel> registerBattleModelForTesters, LocationDescription location, GameConfig gameConfig) { }

	private void Dispose() { }

	private void LoadServerContent(BattleModeDescription battleMode, LocationDescription location, ContentCacheModel contentCacheModel, BattleScreenContent battleScreenContent) { }

	private void LoadServerContentItem(NotInstantiateLoadedContent<TextAsset> contentTextAsset, TryParse<TContent> parseContentFunc, Action<TContent> cacheFunc) { }

	public override void Update() { }

}

