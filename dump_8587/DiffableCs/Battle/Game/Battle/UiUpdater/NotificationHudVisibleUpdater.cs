namespace Game.Battle.UiUpdater;

public class NotificationHudVisibleUpdater : IUpdater
{
	private readonly RectTransform _notificationHudContainer; //Field offset: 0x10
	private readonly PopUpPresentationDialogModel _presentationDialogModel; //Field offset: 0x18
	private readonly TalkDialogModel _talkDialogModel; //Field offset: 0x20
	private bool _isVisible; //Field offset: 0x28

	public NotificationHudVisibleUpdater(RectTransform notificationHudContainer, PopUpPresentationDialogModel presentationDialogModel, TalkDialogModel talkDialogModel) { }

	private bool IsVisible() { }

	public override void Update() { }

}

