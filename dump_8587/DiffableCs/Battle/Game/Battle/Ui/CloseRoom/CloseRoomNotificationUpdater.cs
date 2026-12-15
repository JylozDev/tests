namespace Game.Battle.Ui.CloseRoom;

public class CloseRoomNotificationUpdater : IUpdater
{
	private readonly CloseRoomView _view; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalNotificationModel _notificationModel; //Field offset: 0x20
	private readonly GlobalNotificationDescription _globalNotificationDescription; //Field offset: 0x28
	private readonly GlobalNotificationKeys _globalNotificationKeys; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private bool _show; //Field offset: 0x40
	private PlayerRoleDescription _role; //Field offset: 0x48

	public CloseRoomNotificationUpdater(CloseRoomView view, BattleModel battleModel, GlobalNotificationModel notificationModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

	private void UpdateStatus(bool show) { }

}

