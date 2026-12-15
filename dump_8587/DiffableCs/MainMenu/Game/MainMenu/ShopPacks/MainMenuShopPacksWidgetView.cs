namespace Game.MainMenu.ShopPacks;

public class MainMenuShopPacksWidgetView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <Button>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CarouselView <Carousel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <Timer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ShopPackTimerState> <TimerState>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private GameObject _timer; //Field offset: 0x40

	public private ClickButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CarouselView Carousel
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

	public MainMenuShopPacksWidgetView() { }

	[CompilerGenerated]
	public ClickButtonView get_Button() { }

	[CompilerGenerated]
	public CarouselView get_Carousel() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_Timer() { }

	[CompilerGenerated]
	public EnumStateElement<ShopPackTimerState> get_TimerState() { }

	[CompilerGenerated]
	private void set_Button(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Carousel(CarouselView value) { }

	[CompilerGenerated]
	private void set_Timer(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_TimerState(EnumStateElement<ShopPackTimerState> value) { }

	public void SetTimerVisible(bool isVisible) { }

}

