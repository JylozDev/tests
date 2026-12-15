namespace Game.Realm.BuySettlement;

public class BuySettlementView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Close>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BgClose>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ClickableButtonWithLoadingView <BuyButton>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <TaxesBenefits>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private TextLabel<String, String> _settlementName; //Field offset: 0x40
	[SerializeField]
	private TextLabel<Int32, Int32> _limitOfPurchases; //Field offset: 0x48
	[SerializeField]
	private StateElementBase _limitOfPurchasesActive; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private ConditionDescriptionView[] <ConditionDescriptions>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private ConditionItemView[] <ConditionItems>k__BackingField; //Field offset: 0x60

	public private ClickButtonView BgClose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickableButtonWithLoadingView BuyButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Close
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ConditionDescriptionView[] ConditionDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ConditionItemView[] ConditionItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent TaxesBenefits
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BuySettlementView() { }

	[CompilerGenerated]
	public ClickButtonView get_BgClose() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView get_BuyButton() { }

	[CompilerGenerated]
	public CompositeButtonView get_Close() { }

	[CompilerGenerated]
	public ConditionDescriptionView[] get_ConditionDescriptions() { }

	[CompilerGenerated]
	public ConditionItemView[] get_ConditionItems() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_TaxesBenefits() { }

	[CompilerGenerated]
	private void set_BgClose(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_BuyButton(ClickableButtonWithLoadingView value) { }

	[CompilerGenerated]
	private void set_Close(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ConditionDescriptions(ConditionDescriptionView[] value) { }

	[CompilerGenerated]
	private void set_ConditionItems(ConditionItemView[] value) { }

	[CompilerGenerated]
	private void set_TaxesBenefits(LocalizeStringEvent value) { }

	public void SetOwnCount(int count, int maxCount) { }

	public void SetSettlementName(string name, string number) { }

}

