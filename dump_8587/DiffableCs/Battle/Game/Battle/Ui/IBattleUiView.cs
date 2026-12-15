namespace Game.Battle.Ui;

public interface IBattleUiView
{

	public AmmoBarView AmmoBarView
	{
		 get { } //Length: 0
	}

	public Image BlockedShotMarker
	{
		 get { } //Length: 0
	}

	public VignetteBloodView BloodVignette
	{
		 get { } //Length: 0
	}

	public CargoUiView CargoUiView
	{
		 get { } //Length: 0
	}

	public StateElementBase CharacterStateGroup
	{
		 get { } //Length: 0
	}

	public ChatHudView ChatHudView
	{
		 get { } //Length: 0
	}

	public Image CinematicFade
	{
		 get { } //Length: 0
	}

	public ClanBattleFlagHudView ClanBattleFlagHudView
	{
		 get { } //Length: 0
	}

	public ClanBattleQuestPanelView ClanBattleQuestPanelView
	{
		 get { } //Length: 0
	}

	public ClanBattleTeamsProgressView ClanBattleTeamsProgressView
	{
		 get { } //Length: 0
	}

	public ClanShowdownIconUiView ClanShowdownIconUiView
	{
		 get { } //Length: 0
	}

	public CloseRoomView CloseRoomView
	{
		 get { } //Length: 0
	}

	public CompassView Compass
	{
		 get { } //Length: 0
	}

	public RectTransform DamagePopupParent
	{
		 get { } //Length: 0
	}

	public DeferredAlarmView DeferredAlarmView
	{
		 get { } //Length: 0
	}

	public GameObject[] DisabledHudsForIntro
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public StateElementBase EmotionState
	{
		 get { } //Length: 0
	}

	public ForceLeavePanelView ForceLeavePanelView
	{
		 get { } //Length: 0
	}

	public HelicopterHeightView HelicopterHeightView
	{
		 get { } //Length: 0
	}

	public StateElementBase HelicopterInputHintState
	{
		 get { } //Length: 0
	}

	public HoldingCellTimerView HoldingCellTimerView
	{
		 get { } //Length: 0
	}

	public HudActiveView HudActiveView
	{
		 get { } //Length: 0
	}

	public IncomingDamageNotificationsView IncomingDamageNotificationsView
	{
		 get { } //Length: 0
	}

	public InventoryCapacityView InventoryCapacityView
	{
		 get { } //Length: 0
	}

	public KillLogsView KillLogsView
	{
		 get { } //Length: 0
	}

	public LocationBorderExitSnackbarView LocationBorderExitSnackbarView
	{
		 get { } //Length: 0
	}

	public LocationNameView LocationName
	{
		 get { } //Length: 0
	}

	public LocationNameView LocationNameIntro
	{
		 get { } //Length: 0
	}

	public GameObject MailContainer
	{
		 get { } //Length: 0
	}

	public RectTransform MarkersHintParent
	{
		 get { } //Length: 0
	}

	public RectTransform MarkersParent
	{
		 get { } //Length: 0
	}

	public MinimapView MinimapView
	{
		 get { } //Length: 0
	}

	public NetGraphView NetGraphView
	{
		 get { } //Length: 0
	}

	public NetStatsView NetStatsView
	{
		 get { } //Length: 0
	}

	public NetworkIssuesView NetworkIssuesView
	{
		 get { } //Length: 0
	}

	public RectTransform NicknameContainer
	{
		 get { } //Length: 0
	}

	public TweenAnimation NicknameContainerCanvasAnimation
	{
		 get { } //Length: 0
	}

	public PerformanceInfoView PerformanceInfoView
	{
		 get { } //Length: 0
	}

	public Transform PlayerDynamicBuffsParent
	{
		 get { } //Length: 0
	}

	public StateElementBase PlayerRoleState
	{
		 get { } //Length: 0
	}

	public Transform PlayerStaticBuffsParent
	{
		 get { } //Length: 0
	}

	public GameObject PlotAlarmView
	{
		 get { } //Length: 0
	}

	public QuestEventView QuestEventView
	{
		 get { } //Length: 0
	}

	public QuestTutorialView QuestTutorialView
	{
		 get { } //Length: 0
	}

	public ItemQuickSlotPocketView[] QuickSlotsViews
	{
		 get { } //Length: 0
	}

	public RadioNotificationView RadioNotificationView
	{
		 get { } //Length: 0
	}

	public StateElementBase RadioState
	{
		 get { } //Length: 0
	}

	public TweenAnimation SkipIntroHideAnimation
	{
		 get { } //Length: 0
	}

	public GameObject SkipIntroHint
	{
		 get { } //Length: 0
	}

	public StaminaBarView StaminaBarView
	{
		 get { } //Length: 0
	}

	public SurrenderHighlightAnimationView SurrenderHighlightAnimationView
	{
		 get { } //Length: 0
	}

	public SurrenderOrderView SurrenderOrderView
	{
		 get { } //Length: 0
	}

	public SurrenderView SurrenderView
	{
		 get { } //Length: 0
	}

	public IconNotificationView TaxPointIconUiView
	{
		 get { } //Length: 0
	}

	public TipPanelView TipPanelView
	{
		 get { } //Length: 0
	}

	public GameObject VendorTreeHintContainer
	{
		 get { } //Length: 0
	}

	public NewContentIndicatorView VendorTreeHintIndicatorView
	{
		 get { } //Length: 0
	}

	public VignetteView Vignette
	{
		 get { } //Length: 0
	}

	public VoiceChatBattleDebugView VoiceChatBattleDebugView
	{
		 get { } //Length: 0
	}

	public GameObject VoiceIssuesView
	{
		 get { } //Length: 0
	}

	public ItemQuickSlotWeaponView WeaponFirstView
	{
		 get { } //Length: 0
	}

	public ItemQuickSlotWeaponView WeaponSecondView
	{
		 get { } //Length: 0
	}

	public AmmoBarView get_AmmoBarView() { }

	public Image get_BlockedShotMarker() { }

	public VignetteBloodView get_BloodVignette() { }

	public CargoUiView get_CargoUiView() { }

	public StateElementBase get_CharacterStateGroup() { }

	public ChatHudView get_ChatHudView() { }

	public Image get_CinematicFade() { }

	public ClanBattleFlagHudView get_ClanBattleFlagHudView() { }

	public ClanBattleQuestPanelView get_ClanBattleQuestPanelView() { }

	public ClanBattleTeamsProgressView get_ClanBattleTeamsProgressView() { }

	public ClanShowdownIconUiView get_ClanShowdownIconUiView() { }

	public CloseRoomView get_CloseRoomView() { }

	public CompassView get_Compass() { }

	public RectTransform get_DamagePopupParent() { }

	public DeferredAlarmView get_DeferredAlarmView() { }

	public GameObject[] get_DisabledHudsForIntro() { }

	public StateElementBase get_EmotionState() { }

	public ForceLeavePanelView get_ForceLeavePanelView() { }

	public HelicopterHeightView get_HelicopterHeightView() { }

	public StateElementBase get_HelicopterInputHintState() { }

	public HoldingCellTimerView get_HoldingCellTimerView() { }

	public HudActiveView get_HudActiveView() { }

	public IncomingDamageNotificationsView get_IncomingDamageNotificationsView() { }

	public InventoryCapacityView get_InventoryCapacityView() { }

	public KillLogsView get_KillLogsView() { }

	public LocationBorderExitSnackbarView get_LocationBorderExitSnackbarView() { }

	public LocationNameView get_LocationName() { }

	public LocationNameView get_LocationNameIntro() { }

	public GameObject get_MailContainer() { }

	public RectTransform get_MarkersHintParent() { }

	public RectTransform get_MarkersParent() { }

	public MinimapView get_MinimapView() { }

	public NetGraphView get_NetGraphView() { }

	public NetStatsView get_NetStatsView() { }

	public NetworkIssuesView get_NetworkIssuesView() { }

	public RectTransform get_NicknameContainer() { }

	public TweenAnimation get_NicknameContainerCanvasAnimation() { }

	public PerformanceInfoView get_PerformanceInfoView() { }

	public Transform get_PlayerDynamicBuffsParent() { }

	public StateElementBase get_PlayerRoleState() { }

	public Transform get_PlayerStaticBuffsParent() { }

	public GameObject get_PlotAlarmView() { }

	public QuestEventView get_QuestEventView() { }

	public QuestTutorialView get_QuestTutorialView() { }

	public ItemQuickSlotPocketView[] get_QuickSlotsViews() { }

	public RadioNotificationView get_RadioNotificationView() { }

	public StateElementBase get_RadioState() { }

	public TweenAnimation get_SkipIntroHideAnimation() { }

	public GameObject get_SkipIntroHint() { }

	public StaminaBarView get_StaminaBarView() { }

	public SurrenderHighlightAnimationView get_SurrenderHighlightAnimationView() { }

	public SurrenderOrderView get_SurrenderOrderView() { }

	public SurrenderView get_SurrenderView() { }

	public IconNotificationView get_TaxPointIconUiView() { }

	public TipPanelView get_TipPanelView() { }

	public GameObject get_VendorTreeHintContainer() { }

	public NewContentIndicatorView get_VendorTreeHintIndicatorView() { }

	public VignetteView get_Vignette() { }

	public VoiceChatBattleDebugView get_VoiceChatBattleDebugView() { }

	public GameObject get_VoiceIssuesView() { }

	public ItemQuickSlotWeaponView get_WeaponFirstView() { }

	public ItemQuickSlotWeaponView get_WeaponSecondView() { }

	public void set_DisabledHudsForIntro(GameObject[] value) { }

}

