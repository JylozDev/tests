namespace Game.Battle.Ui.HUD;

public class HudActiveUpdater : IUpdater
{
	private enum CharacterVariantState : int
	{
		Idle = 0,
		Dead = 1,
		InVehicleDriver = 2,
		InVehiclePassenger = 3,
		InsideHideObject = 4,
		Arrested = 5,
		ArrestedProcess = 6,
		Knockout = 7,
		Swimming = 8,
	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly HudActiveView _view; //Field offset: 0x18
	private readonly TopHudActivateView _topView; //Field offset: 0x20
	private readonly PersonalNotificationView _personalNotificationView; //Field offset: 0x28
	private readonly PersonalNotificationView _personalCodexNotificationView; //Field offset: 0x30
	private readonly GameObject _hudContainer; //Field offset: 0x38
	private readonly BattleModeDescription _battleMode; //Field offset: 0x40
	private readonly ClanModel _clanModel; //Field offset: 0x48
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x50
	private readonly INow _now; //Field offset: 0x58
	private readonly ClientCodexModel _codexModel; //Field offset: 0x60
	private readonly SocialModel _socialModel; //Field offset: 0x68
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x70
	private readonly IChangeBufferValue<Boolean> _streamerMode; //Field offset: 0x78
	private readonly ScreenOpenChecker _screensToHideNotificationChecker; //Field offset: 0x80
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"unlocked", "viewed"})]
	private ValueTuple<Int32, Int32> _hintsCount; //Field offset: 0x88
	private bool _wasDeadOrArrested; //Field offset: 0x90

	public HudActiveUpdater(IBattleEntitiesModel battleEntitiesModel, HudActiveView view, TopHudActivateView topView, GlobalModel globalModel, BattleScreenContent battleScreenContent, BattleModel battleModel, UiContainersView uiContainersView, PersonalNotificationView personalNotificationView, PersonalNotificationView personalCodexNotificationView) { }

	private CharacterVariantState GetCharacterState(BattleCharacterModel player) { }

	private void GetVehicleState(PlayerEntityModel player, out bool inVehicle, out bool inCar, out CarModel carModel, out bool inHelicopter, out bool isDriver, out bool canChangeRadio) { }

	private bool IsGlobalNotificationsVisible(CharacterVariantState characterState) { }

	private static bool IsQuickSlotsVisible(CharacterVariantState characterState, bool isInVehicle, PlayerRoleDescription role) { }

	private ValueTuple<Boolean, WeaponDescription> TryGetWeapon() { }

	public override void Update() { }

	private void UpdateHudView(CharacterVariantState characterState) { }

	private void UpdateTopHudView(CharacterVariantState characterState) { }

	private bool UseAvailable(CharacterVariantState characterState) { }

}

