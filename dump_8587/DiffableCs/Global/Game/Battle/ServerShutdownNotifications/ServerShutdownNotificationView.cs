namespace Game.Battle.ServerShutdownNotifications;

public class ServerShutdownNotificationView : MonoBehaviour
{
	internal enum TimeState : int
	{
		StaticTime = 0,
		DynamicTime = 1,
	}

	[SerializeField]
	private TextLabel<Int32> _timeStatic; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Int32> _timeDynamic; //Field offset: 0x28
	[SerializeField]
	private TweenGroup _openAnimation; //Field offset: 0x30
	[SerializeField]
	private TweenGroup _closeAnimation; //Field offset: 0x38
	[SerializeField]
	private EnumStateElement<TimeState> _timeStateElement; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <StateByDevice>k__BackingField; //Field offset: 0x48

	public bool IsAnimationPlaying
	{
		 get { } //Length: 63
	}

	public private StateGroup StateByDevice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ServerShutdownNotificationView() { }

	public bool get_IsAnimationPlaying() { }

	[CompilerGenerated]
	public StateGroup get_StateByDevice() { }

	public void Hide() { }

	[CompilerGenerated]
	private void set_StateByDevice(StateGroup value) { }

	public void SetState(TimeState state) { }

	public void SetTime(TimeSpan timeSpan) { }

	public void Show() { }

}

