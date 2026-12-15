namespace Game.Battle.Ui;

public class ForceLeavePanelView : MonoBehaviour
{
	internal enum State : int
	{
		Heal = 0,
		Handcuff = 1,
	}

	[SerializeField]
	private TextMeshProUGUI _timer; //Field offset: 0x20
	[SerializeField]
	private Animation _animation; //Field offset: 0x28
	[SerializeField]
	private StateGroup _state; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ClickButtonView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <OfferBribeButtonView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <BribeAmountText>k__BackingField; //Field offset: 0x48
	private bool _isPlaying; //Field offset: 0x50

	public private TextLabel<Money> BribeAmountText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView ClickButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView OfferBribeButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ForceLeavePanelView() { }

	[CompilerGenerated]
	public TextLabel<Money> get_BribeAmountText() { }

	[CompilerGenerated]
	public ClickButtonView get_ClickButtonView() { }

	[CompilerGenerated]
	public ClickButtonView get_OfferBribeButtonView() { }

	private void OnEnable() { }

	public void PlayOpenAnimation() { }

	[CompilerGenerated]
	private void set_BribeAmountText(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_ClickButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_OfferBribeButtonView(ClickButtonView value) { }

	public void SetState(State state) { }

	public void SetTimer(long time) { }

	private void Update() { }

}

