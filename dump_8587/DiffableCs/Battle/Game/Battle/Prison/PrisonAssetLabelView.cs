namespace Game.Battle.Prison;

public class PrisonAssetLabelView : MonoBehaviour
{
	private enum MoneyState : int
	{
		HasMoney = 0,
		Zero = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <MoneyLabel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<MoneyState> <MoneyStateView>k__BackingField; //Field offset: 0x28

	private TextLabel<Money> MoneyLabel
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private EnumStateElement<MoneyState> MoneyStateView
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PrisonAssetLabelView() { }

	[CompilerGenerated]
	private TextLabel<Money> get_MoneyLabel() { }

	[CompilerGenerated]
	private EnumStateElement<MoneyState> get_MoneyStateView() { }

	public void Set(Money money) { }

	[CompilerGenerated]
	private void set_MoneyLabel(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_MoneyStateView(EnumStateElement<MoneyState> value) { }

}

