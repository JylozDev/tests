namespace Game.Battle.Ui;

public abstract class BattleUiView : MonoBehaviour, IBattleUiView
{
	[CompilerGenerated]
	[Header("BattleUiView")]
	[SerializeField]
	private GameObject[] <DisabledHudsForIntro>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Image <CinematicFade>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private VignetteView <Vignette>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private VignetteBloodView <BloodVignette>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private IncomingDamageNotificationsView <IncomingDamageNotificationsView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <PlayerRoleState>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <CharacterStateGroup>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private ItemQuickSlotPocketView[] <QuickSlotsViews>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private ItemQuickSlotWeaponView <WeaponFirstView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private ItemQuickSlotWeaponView <WeaponSecondView>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <NicknameContainer>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private TweenAnimation <NicknameContainerCanvasAnimation>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <MarkersParent>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <MarkersHintParent>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <DamagePopupParent>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private TipPanelView <TipPanelView>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private MinimapView <MinimapView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private PerformanceInfoView <PerformanceInfoView>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private NetworkIssuesView <NetworkIssuesView>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private GameObject <VoiceIssuesView>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Image <BlockedShotMarker>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private InventoryCapacityView <InventoryCapacityView>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private SurrenderView <SurrenderView>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private SurrenderHighlightAnimationView <SurrenderHighlightAnimationView>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private SurrenderOrderView <SurrenderOrderView>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private ForceLeavePanelView <ForceLeavePanelView>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[Header("Quests")]
	[SerializeField]
	private QuestTutorialView <QuestTutorialView>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private QuestEventView <QuestEventView>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private CloseRoomView <CloseRoomView>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private LocationNameView <LocationName>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private LocationNameView <LocationNameIntro>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SkipIntroHint>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private TweenAnimation <SkipIntroHideAnimation>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private LocationBorderExitSnackbarView <LocationBorderExitSnackbarView>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private DeferredAlarmView <DeferredAlarmView>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private HelicopterHeightView <HelicopterHeightView>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <HelicopterInputHintState>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private HudActiveView <HudActiveView>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <RadioState>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <EmotionState>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private GameObject <MailContainer>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private GameObject <VendorTreeHintContainer>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <VendorTreeHintIndicatorView>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private CompassView <Compass>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private ClanBattleQuestPanelView <ClanBattleQuestPanelView>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private ClanBattleTeamsProgressView <ClanBattleTeamsProgressView>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[SerializeField]
	private ClanShowdownIconUiView <ClanShowdownIconUiView>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private IconNotificationView <TaxPointIconUiView>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private ClanBattleFlagHudView <ClanBattleFlagHudView>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private CargoUiView <CargoUiView>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private ChatHudView <ChatHudView>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[SerializeField]
	private TermImprisonmentView <TermImprisonmentView>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[SerializeField]
	private NetStatsView <NetStatsView>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[SerializeField]
	private NetGraphView <NetGraphView>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	private KillLogsView <KillLogsView>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[SerializeField]
	private RadioNotificationView <RadioNotificationView>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	private StaminaBarView <StaminaBarView>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[SerializeField]
	private AmmoBarView <AmmoBarView>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	[SerializeField]
	private GameObject <PlotAlarmView>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	[SerializeField]
	private HoldingCellTimerView <HoldingCellTimerView>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	[SerializeField]
	private Transform <PlayerStaticBuffsParent>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	[SerializeField]
	private Transform <PlayerDynamicBuffsParent>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	[SerializeField]
	private VoiceChatBattleDebugView <VoiceChatBattleDebugView>k__BackingField; //Field offset: 0x210

	public private override AmmoBarView AmmoBarView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override Image BlockedShotMarker
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override VignetteBloodView BloodVignette
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override CargoUiView CargoUiView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override StateElementBase CharacterStateGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override ChatHudView ChatHudView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override Image CinematicFade
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override ClanBattleFlagHudView ClanBattleFlagHudView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override ClanBattleQuestPanelView ClanBattleQuestPanelView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override ClanBattleTeamsProgressView ClanBattleTeamsProgressView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override ClanShowdownIconUiView ClanShowdownIconUiView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override CloseRoomView CloseRoomView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override CompassView Compass
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override RectTransform DamagePopupParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override DeferredAlarmView DeferredAlarmView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public override GameObject[] DisabledHudsForIntro
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private override StateElementBase EmotionState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override ForceLeavePanelView ForceLeavePanelView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override HelicopterHeightView HelicopterHeightView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override StateElementBase HelicopterInputHintState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override HoldingCellTimerView HoldingCellTimerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override HudActiveView HudActiveView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override IncomingDamageNotificationsView IncomingDamageNotificationsView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override InventoryCapacityView InventoryCapacityView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override KillLogsView KillLogsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override LocationBorderExitSnackbarView LocationBorderExitSnackbarView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override LocationNameView LocationName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override LocationNameView LocationNameIntro
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override GameObject MailContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override RectTransform MarkersHintParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override RectTransform MarkersParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private override MinimapView MinimapView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override NetGraphView NetGraphView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override NetStatsView NetStatsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override NetworkIssuesView NetworkIssuesView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override RectTransform NicknameContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override TweenAnimation NicknameContainerCanvasAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override PerformanceInfoView PerformanceInfoView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override Transform PlayerDynamicBuffsParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override StateElementBase PlayerRoleState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override Transform PlayerStaticBuffsParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override GameObject PlotAlarmView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override QuestEventView QuestEventView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override QuestTutorialView QuestTutorialView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override ItemQuickSlotPocketView[] QuickSlotsViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override RadioNotificationView RadioNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override StateElementBase RadioState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override TweenAnimation SkipIntroHideAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override GameObject SkipIntroHint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override StaminaBarView StaminaBarView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override SurrenderHighlightAnimationView SurrenderHighlightAnimationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override SurrenderOrderView SurrenderOrderView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override SurrenderView SurrenderView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override IconNotificationView TaxPointIconUiView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TermImprisonmentView TermImprisonmentView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override TipPanelView TipPanelView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override GameObject VendorTreeHintContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override NewContentIndicatorView VendorTreeHintIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override VignetteView Vignette
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override VoiceChatBattleDebugView VoiceChatBattleDebugView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override GameObject VoiceIssuesView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private override ItemQuickSlotWeaponView WeaponFirstView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override ItemQuickSlotWeaponView WeaponSecondView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected BattleUiView() { }

	[CompilerGenerated]
	public override AmmoBarView get_AmmoBarView() { }

	[CompilerGenerated]
	public override Image get_BlockedShotMarker() { }

	[CompilerGenerated]
	public override VignetteBloodView get_BloodVignette() { }

	[CompilerGenerated]
	public override CargoUiView get_CargoUiView() { }

	[CompilerGenerated]
	public override StateElementBase get_CharacterStateGroup() { }

	[CompilerGenerated]
	public override ChatHudView get_ChatHudView() { }

	[CompilerGenerated]
	public override Image get_CinematicFade() { }

	[CompilerGenerated]
	public override ClanBattleFlagHudView get_ClanBattleFlagHudView() { }

	[CompilerGenerated]
	public override ClanBattleQuestPanelView get_ClanBattleQuestPanelView() { }

	[CompilerGenerated]
	public override ClanBattleTeamsProgressView get_ClanBattleTeamsProgressView() { }

	[CompilerGenerated]
	public override ClanShowdownIconUiView get_ClanShowdownIconUiView() { }

	[CompilerGenerated]
	public override CloseRoomView get_CloseRoomView() { }

	[CompilerGenerated]
	public override CompassView get_Compass() { }

	[CompilerGenerated]
	public override RectTransform get_DamagePopupParent() { }

	[CompilerGenerated]
	public override DeferredAlarmView get_DeferredAlarmView() { }

	[CompilerGenerated]
	public override GameObject[] get_DisabledHudsForIntro() { }

	[CompilerGenerated]
	public override StateElementBase get_EmotionState() { }

	[CompilerGenerated]
	public override ForceLeavePanelView get_ForceLeavePanelView() { }

	[CompilerGenerated]
	public override HelicopterHeightView get_HelicopterHeightView() { }

	[CompilerGenerated]
	public override StateElementBase get_HelicopterInputHintState() { }

	[CompilerGenerated]
	public override HoldingCellTimerView get_HoldingCellTimerView() { }

	[CompilerGenerated]
	public override HudActiveView get_HudActiveView() { }

	[CompilerGenerated]
	public override IncomingDamageNotificationsView get_IncomingDamageNotificationsView() { }

	[CompilerGenerated]
	public override InventoryCapacityView get_InventoryCapacityView() { }

	[CompilerGenerated]
	public override KillLogsView get_KillLogsView() { }

	[CompilerGenerated]
	public override LocationBorderExitSnackbarView get_LocationBorderExitSnackbarView() { }

	[CompilerGenerated]
	public override LocationNameView get_LocationName() { }

	[CompilerGenerated]
	public override LocationNameView get_LocationNameIntro() { }

	[CompilerGenerated]
	public override GameObject get_MailContainer() { }

	[CompilerGenerated]
	public override RectTransform get_MarkersHintParent() { }

	[CompilerGenerated]
	public override RectTransform get_MarkersParent() { }

	[CompilerGenerated]
	public override MinimapView get_MinimapView() { }

	[CompilerGenerated]
	public override NetGraphView get_NetGraphView() { }

	[CompilerGenerated]
	public override NetStatsView get_NetStatsView() { }

	[CompilerGenerated]
	public override NetworkIssuesView get_NetworkIssuesView() { }

	[CompilerGenerated]
	public override RectTransform get_NicknameContainer() { }

	[CompilerGenerated]
	public override TweenAnimation get_NicknameContainerCanvasAnimation() { }

	[CompilerGenerated]
	public override PerformanceInfoView get_PerformanceInfoView() { }

	[CompilerGenerated]
	public override Transform get_PlayerDynamicBuffsParent() { }

	[CompilerGenerated]
	public override StateElementBase get_PlayerRoleState() { }

	[CompilerGenerated]
	public override Transform get_PlayerStaticBuffsParent() { }

	[CompilerGenerated]
	public override GameObject get_PlotAlarmView() { }

	[CompilerGenerated]
	public override QuestEventView get_QuestEventView() { }

	[CompilerGenerated]
	public override QuestTutorialView get_QuestTutorialView() { }

	[CompilerGenerated]
	public override ItemQuickSlotPocketView[] get_QuickSlotsViews() { }

	[CompilerGenerated]
	public override RadioNotificationView get_RadioNotificationView() { }

	[CompilerGenerated]
	public override StateElementBase get_RadioState() { }

	[CompilerGenerated]
	public override TweenAnimation get_SkipIntroHideAnimation() { }

	[CompilerGenerated]
	public override GameObject get_SkipIntroHint() { }

	[CompilerGenerated]
	public override StaminaBarView get_StaminaBarView() { }

	[CompilerGenerated]
	public override SurrenderHighlightAnimationView get_SurrenderHighlightAnimationView() { }

	[CompilerGenerated]
	public override SurrenderOrderView get_SurrenderOrderView() { }

	[CompilerGenerated]
	public override SurrenderView get_SurrenderView() { }

	[CompilerGenerated]
	public override IconNotificationView get_TaxPointIconUiView() { }

	[CompilerGenerated]
	public TermImprisonmentView get_TermImprisonmentView() { }

	[CompilerGenerated]
	public override TipPanelView get_TipPanelView() { }

	[CompilerGenerated]
	public override GameObject get_VendorTreeHintContainer() { }

	[CompilerGenerated]
	public override NewContentIndicatorView get_VendorTreeHintIndicatorView() { }

	[CompilerGenerated]
	public override VignetteView get_Vignette() { }

	[CompilerGenerated]
	public override VoiceChatBattleDebugView get_VoiceChatBattleDebugView() { }

	[CompilerGenerated]
	public override GameObject get_VoiceIssuesView() { }

	[CompilerGenerated]
	public override ItemQuickSlotWeaponView get_WeaponFirstView() { }

	[CompilerGenerated]
	public override ItemQuickSlotWeaponView get_WeaponSecondView() { }

	[CompilerGenerated]
	private void set_AmmoBarView(AmmoBarView value) { }

	[CompilerGenerated]
	private void set_BlockedShotMarker(Image value) { }

	[CompilerGenerated]
	private void set_BloodVignette(VignetteBloodView value) { }

	[CompilerGenerated]
	private void set_CargoUiView(CargoUiView value) { }

	[CompilerGenerated]
	private void set_CharacterStateGroup(StateElementBase value) { }

	[CompilerGenerated]
	private void set_ChatHudView(ChatHudView value) { }

	[CompilerGenerated]
	private void set_CinematicFade(Image value) { }

	[CompilerGenerated]
	private void set_ClanBattleFlagHudView(ClanBattleFlagHudView value) { }

	[CompilerGenerated]
	private void set_ClanBattleQuestPanelView(ClanBattleQuestPanelView value) { }

	[CompilerGenerated]
	private void set_ClanBattleTeamsProgressView(ClanBattleTeamsProgressView value) { }

	[CompilerGenerated]
	private void set_ClanShowdownIconUiView(ClanShowdownIconUiView value) { }

	[CompilerGenerated]
	private void set_CloseRoomView(CloseRoomView value) { }

	[CompilerGenerated]
	private void set_Compass(CompassView value) { }

	[CompilerGenerated]
	private void set_DamagePopupParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_DeferredAlarmView(DeferredAlarmView value) { }

	[CompilerGenerated]
	public override void set_DisabledHudsForIntro(GameObject[] value) { }

	[CompilerGenerated]
	private void set_EmotionState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_ForceLeavePanelView(ForceLeavePanelView value) { }

	[CompilerGenerated]
	private void set_HelicopterHeightView(HelicopterHeightView value) { }

	[CompilerGenerated]
	private void set_HelicopterInputHintState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_HoldingCellTimerView(HoldingCellTimerView value) { }

	[CompilerGenerated]
	private void set_HudActiveView(HudActiveView value) { }

	[CompilerGenerated]
	private void set_IncomingDamageNotificationsView(IncomingDamageNotificationsView value) { }

	[CompilerGenerated]
	private void set_InventoryCapacityView(InventoryCapacityView value) { }

	[CompilerGenerated]
	private void set_KillLogsView(KillLogsView value) { }

	[CompilerGenerated]
	private void set_LocationBorderExitSnackbarView(LocationBorderExitSnackbarView value) { }

	[CompilerGenerated]
	private void set_LocationName(LocationNameView value) { }

	[CompilerGenerated]
	private void set_LocationNameIntro(LocationNameView value) { }

	[CompilerGenerated]
	private void set_MailContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_MarkersHintParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_MarkersParent(RectTransform value) { }

	[CompilerGenerated]
	private void set_MinimapView(MinimapView value) { }

	[CompilerGenerated]
	private void set_NetGraphView(NetGraphView value) { }

	[CompilerGenerated]
	private void set_NetStatsView(NetStatsView value) { }

	[CompilerGenerated]
	private void set_NetworkIssuesView(NetworkIssuesView value) { }

	[CompilerGenerated]
	private void set_NicknameContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_NicknameContainerCanvasAnimation(TweenAnimation value) { }

	[CompilerGenerated]
	private void set_PerformanceInfoView(PerformanceInfoView value) { }

	[CompilerGenerated]
	private void set_PlayerDynamicBuffsParent(Transform value) { }

	[CompilerGenerated]
	private void set_PlayerRoleState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_PlayerStaticBuffsParent(Transform value) { }

	[CompilerGenerated]
	private void set_PlotAlarmView(GameObject value) { }

	[CompilerGenerated]
	private void set_QuestEventView(QuestEventView value) { }

	[CompilerGenerated]
	private void set_QuestTutorialView(QuestTutorialView value) { }

	[CompilerGenerated]
	private void set_QuickSlotsViews(ItemQuickSlotPocketView[] value) { }

	[CompilerGenerated]
	private void set_RadioNotificationView(RadioNotificationView value) { }

	[CompilerGenerated]
	private void set_RadioState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_SkipIntroHideAnimation(TweenAnimation value) { }

	[CompilerGenerated]
	private void set_SkipIntroHint(GameObject value) { }

	[CompilerGenerated]
	private void set_StaminaBarView(StaminaBarView value) { }

	[CompilerGenerated]
	private void set_SurrenderHighlightAnimationView(SurrenderHighlightAnimationView value) { }

	[CompilerGenerated]
	private void set_SurrenderOrderView(SurrenderOrderView value) { }

	[CompilerGenerated]
	private void set_SurrenderView(SurrenderView value) { }

	[CompilerGenerated]
	private void set_TaxPointIconUiView(IconNotificationView value) { }

	[CompilerGenerated]
	private void set_TermImprisonmentView(TermImprisonmentView value) { }

	[CompilerGenerated]
	private void set_TipPanelView(TipPanelView value) { }

	[CompilerGenerated]
	private void set_VendorTreeHintContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_VendorTreeHintIndicatorView(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_Vignette(VignetteView value) { }

	[CompilerGenerated]
	private void set_VoiceChatBattleDebugView(VoiceChatBattleDebugView value) { }

	[CompilerGenerated]
	private void set_VoiceIssuesView(GameObject value) { }

	[CompilerGenerated]
	private void set_WeaponFirstView(ItemQuickSlotWeaponView value) { }

	[CompilerGenerated]
	private void set_WeaponSecondView(ItemQuickSlotWeaponView value) { }

}

