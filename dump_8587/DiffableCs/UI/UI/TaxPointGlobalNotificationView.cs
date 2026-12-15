namespace UI;

public class TaxPointGlobalNotificationView : MonoBehaviour, INotificationView
{
	private enum ActiveType : int
	{
		Hide = 0,
		Visible = 1,
	}

	[SerializeField]
	private TweenGroup _showAnim; //Field offset: 0x20
	[SerializeField]
	private TweenGroup _hideAnim; //Field offset: 0x28
	[SerializeField]
	private EnumStateElement<ActiveType> _visibleState; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _notification; //Field offset: 0x38
	[SerializeField]
	private long _delay; //Field offset: 0x40
	private float _currentTime; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x4C
	private bool _needHide; //Field offset: 0x4D

	public private override bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TaxPointGlobalNotificationView() { }

	[CompilerGenerated]
	public override bool get_IsActive() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	public override void Reset() { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	public void SetActive(bool isActive) { }

	public void SetNotification(string notification) { }

}

