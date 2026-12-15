namespace Game.Global.Notification;

public class PersonalNotificationUpdater : IUpdater
{
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly PersonalNotificationView _personalNotificationView; //Field offset: 0x18
	private readonly PersonalNotificationView _personalCodexNotificationView; //Field offset: 0x20
	private readonly PersonalNotificationView _personalShopPackNotificationView; //Field offset: 0x28
	private readonly PercentBuffNotificationView _percentBuffNotificationView; //Field offset: 0x30
	private readonly UiContainersView _uiContainersView; //Field offset: 0x38
	private PersonalNotificationActionIds _currentActionId; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x44

	public PersonalNotificationUpdater(PersonalNotificationModel personalNotificationModel, PersonalNotificationView personalNotificationView, PersonalNotificationView personalCodexNotificationView, PersonalNotificationView personalShopPackNotificationView, UiContainersView uiContainersView, PercentBuffNotificationView percentBuffNotificationView) { }

	public override void Update() { }

}

