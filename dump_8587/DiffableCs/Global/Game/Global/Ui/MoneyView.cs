namespace Game.Global.Ui;

public class MoneyView : MonoBehaviour
{
	internal enum LoadingState : int
	{
		Loaded = 0,
		Loading = 1,
	}

	internal enum MovingState : int
	{
		Default = 0,
		MoveLeft = 1,
	}

	private const float _duration = 0,5; //Field offset: 0x0
	[SerializeField]
	private Currency _currency; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _moneyText; //Field offset: 0x28
	[SerializeField]
	private StateGroup _movingState; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<LoadingState> <LoadingStateElement>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <Parent>k__BackingField; //Field offset: 0x40
	private long _wasCurrentValue; //Field offset: 0x48
	private long _currentValue; //Field offset: 0x50
	private long _targetValue; //Field offset: 0x58
	private float _lerp; //Field offset: 0x60
	private int _oldSize; //Field offset: 0x64

	public private EnumStateElement<LoadingState> LoadingStateElement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform Parent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MoneyView() { }

	[CompilerGenerated]
	public EnumStateElement<LoadingState> get_LoadingStateElement() { }

	[CompilerGenerated]
	public RectTransform get_Parent() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_LoadingStateElement(EnumStateElement<LoadingState> value) { }

	[CompilerGenerated]
	private void set_Parent(RectTransform value) { }

	private void SetCurrentValue() { }

	public void SetMovingState(MovingState state) { }

	public void SetValue(int value) { }

	public void SetValueInstant(long value) { }

	private void Update() { }

}

