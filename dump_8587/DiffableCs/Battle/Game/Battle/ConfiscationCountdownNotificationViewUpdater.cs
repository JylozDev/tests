namespace Game.Battle;

public class ConfiscationCountdownNotificationViewUpdater : IUpdater
{
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x10
	private readonly ConfiscationFinalMessageView _messageView; //Field offset: 0x18
	private readonly CountdownNotificationView _countdownView; //Field offset: 0x20
	private readonly long _realmLifetimeEndTs; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly int _finalCountdownSeconds; //Field offset: 0x38
	private readonly int _messageLeadSeconds; //Field offset: 0x3C
	private bool _messageShown; //Field offset: 0x40

	public ConfiscationCountdownNotificationViewUpdater(GlobalModel globalModel, ConfiscationFinalMessageView messageView, CountdownNotificationView countdownView, IRegisterDisposable registerDisposable, INow now, int finalCountdownSeconds, int messageLeadSeconds) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	private void HideMessage() { }

	public override void Update() { }

}

