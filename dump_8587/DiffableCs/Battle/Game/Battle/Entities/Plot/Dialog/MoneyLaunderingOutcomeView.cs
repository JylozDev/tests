namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingOutcomeView
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ClaimButton>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <LaunderedMoneyLabel>k__BackingField; //Field offset: 0x18
	[SerializeField]
	private GameObject _effectButtonContainer; //Field offset: 0x20
	[SerializeField]
	private Animation _effectButton; //Field offset: 0x28
	private Nullable<Boolean> _isAnimationActive; //Field offset: 0x30

	public private CompositeButtonView ClaimButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Money> LaunderedMoneyLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MoneyLaunderingOutcomeView() { }

	[CompilerGenerated]
	public CompositeButtonView get_ClaimButton() { }

	[CompilerGenerated]
	public TextLabel<Money> get_LaunderedMoneyLabel() { }

	[CompilerGenerated]
	private void set_ClaimButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_LaunderedMoneyLabel(TextLabel<Money> value) { }

	public void SetVisibleEffectButton(bool value) { }

}

