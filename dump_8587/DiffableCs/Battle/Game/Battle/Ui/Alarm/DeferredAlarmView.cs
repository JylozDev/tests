namespace Game.Battle.Ui.Alarm;

public class DeferredAlarmView : MonoBehaviour
{
	private const int _hide = 0; //Field offset: 0x0
	private const int _visible = 1; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <Timer>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private TweenGroup _showAnim; //Field offset: 0x28
	[SerializeField]
	private TweenGroup _hideAnim; //Field offset: 0x30
	[SerializeField]
	private StateElementBase _visibleState; //Field offset: 0x38
	private bool _needHide; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x41

	public private bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TextLabel<TimeSpan> Timer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DeferredAlarmView() { }

	[CompilerGenerated]
	public bool get_IsActive() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_Timer() { }

	private void LateUpdate() { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	[CompilerGenerated]
	private void set_Timer(TextLabel<TimeSpan> value) { }

	public void SetActive(bool isActive) { }

}

