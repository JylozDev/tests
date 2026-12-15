namespace Game.Global.UI;

public class PriceButtonView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<Money> _price; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Money> _fullPrice; //Field offset: 0x28
	[SerializeField]
	private GameObject _fullPriceRoot; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x38
	private Nullable<Boolean> _fullPriceRootIsActive; //Field offset: 0x40

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PriceButtonView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	public void SetPrice(Money price) { }

	public void SetPrice(Money price, Money fullPrice) { }

}

