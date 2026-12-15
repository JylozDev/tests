namespace Game.Global;

public class ConfiscationDescription : ScriptableObject
{
	[Header("Popup")]
	public ConfiscationPopupTime[] PopupTime; //Field offset: 0x18
	[TimestampToDateTime]
	public int PopupCriticalTime; //Field offset: 0x20
	[Header("Notification")]
	public ConfiscationPopupTime[] NotificationTime; //Field offset: 0x28
	[Header("Final countdown")]
	[Tooltip("Секунды до конфискации, с которых показывается числовой отсчёт")]
	public int FinalCountdownSeconds; //Field offset: 0x30
	[Tooltip("За сколько секунд до числового отсчёта показывается текст")]
	public int FinalMessageLeadSeconds; //Field offset: 0x34

	public ConfiscationDescription() { }

}

