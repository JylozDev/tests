namespace Game.Global.PlotAlarm.View;

public class PlotAlarmNotificationView : MonoBehaviour, INotificationView
{
	internal enum NotificationState : int
	{
		Self = 0,
		User = 1,
		UserWithSettlement = 2,
	}

	[SerializeField]
	private Animation _animation; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString, Int32> <LocationTextLabel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String> <DescriptionWithUsernameTextLabel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<NotificationState> <State>k__BackingField; //Field offset: 0x38

	public private TextLabel<String> DescriptionWithUsernameTextLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public private TextLabel<LocalizedString, Int32> LocationTextLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<NotificationState> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PlotAlarmNotificationView() { }

	[CompilerGenerated]
	public TextLabel<String> get_DescriptionWithUsernameTextLabel() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString, Int32> get_LocationTextLabel() { }

	[CompilerGenerated]
	public EnumStateElement<NotificationState> get_State() { }

	private void OnDisable() { }

	public void Play() { }

	public override void Reset() { }

	[CompilerGenerated]
	private void set_DescriptionWithUsernameTextLabel(TextLabel<String> value) { }

	[CompilerGenerated]
	private void set_LocationTextLabel(TextLabel<LocalizedString, Int32> value) { }

	[CompilerGenerated]
	private void set_State(EnumStateElement<NotificationState> value) { }

	private void Update() { }

}

