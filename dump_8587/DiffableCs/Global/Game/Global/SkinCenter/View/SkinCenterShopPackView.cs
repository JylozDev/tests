namespace Game.Global.SkinCenter.View;

public class SkinCenterShopPackView : MonoBehaviour
{
	internal enum State : int
	{
		TimerOn = 0,
		TimerOff = 1,
		Purchased = 2,
	}

	[SerializeField]
	private EnumStateElement<State> _stateView; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _price; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _header; //Field offset: 0x30
	[SerializeField]
	private Image _background; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <Timer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ShopPackTimerState> <TimerState>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ChosenCompositeButtonView <ButtonView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LoadingView <LoadingView>k__BackingField; //Field offset: 0x58

	public private ChosenCompositeButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadingView LoadingView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> Timer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ShopPackTimerState> TimerState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterShopPackView() { }

	[CompilerGenerated]
	public ChosenCompositeButtonView get_ButtonView() { }

	[CompilerGenerated]
	public LoadingView get_LoadingView() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_Timer() { }

	[CompilerGenerated]
	public EnumStateElement<ShopPackTimerState> get_TimerState() { }

	[CompilerGenerated]
	private void set_ButtonView(ChosenCompositeButtonView value) { }

	[CompilerGenerated]
	private void set_LoadingView(LoadingView value) { }

	[CompilerGenerated]
	private void set_Timer(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_TimerState(EnumStateElement<ShopPackTimerState> value) { }

	public void SetBackground(Sprite sprite) { }

	public void SetHeader(LocalizedString header) { }

	public void SetPrice(Money value) { }

	public void SetState(State state) { }

}

