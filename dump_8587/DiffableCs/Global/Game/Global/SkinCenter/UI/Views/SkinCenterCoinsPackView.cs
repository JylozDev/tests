namespace Game.Global.SkinCenter.UI.Views;

public class SkinCenterCoinsPackView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Текстовые поля с указанием количество приобретаемых монет без учета бонуса")]
	private TextLabel<Money>[] <BaseCryptoCoinsCountLabel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Текстовое поле - бонусное количество покупаемых монет")]
	private TextLabel<Int32> <MainCryptoCoinsCountLabel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <BonusCryptoCoinsCountLabel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Текстовое поле с процентным значением скидки")]
	private TextLabel<Int32> <DiscountLabel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Текстовое поле - цена без скидки.")]
	private TextLabel<MoneyFloat> <PriceBeforeDiscountLabel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Текстовые поля - цена пака в реальных деньгах (готовая строка из TransactionTierDescription.SteamDescriptions)")]
	private TextLabel<String>[] <PriceLabel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Состояние нет скидки/есть скидка")]
	private StateElementBase <DiscountState>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Состояние нет бонуса/есть бонус")]
	private StateElementBase <BonusCryptoState>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Внешний вид пака")]
	private ImageView <PackImage>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Кнопка покупки пака")]
	private CompositeButtonView <BuyPackButton>k__BackingField; //Field offset: 0x68

	private TextLabel<Money>[] BaseCryptoCoinsCountLabel
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextLabel<Int32> BonusCryptoCoinsCountLabel
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private StateElementBase BonusCryptoState
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView BuyPackButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextLabel<Int32> DiscountLabel
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private StateElementBase DiscountState
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextLabel<Int32> MainCryptoCoinsCountLabel
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ImageView PackImage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextLabel<MoneyFloat> PriceBeforeDiscountLabel
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextLabel<String>[] PriceLabel
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterCoinsPackView() { }

	[CompilerGenerated]
	private TextLabel<Money>[] get_BaseCryptoCoinsCountLabel() { }

	[CompilerGenerated]
	private TextLabel<Int32> get_BonusCryptoCoinsCountLabel() { }

	[CompilerGenerated]
	private StateElementBase get_BonusCryptoState() { }

	[CompilerGenerated]
	public CompositeButtonView get_BuyPackButton() { }

	[CompilerGenerated]
	private TextLabel<Int32> get_DiscountLabel() { }

	[CompilerGenerated]
	private StateElementBase get_DiscountState() { }

	[CompilerGenerated]
	private TextLabel<Int32> get_MainCryptoCoinsCountLabel() { }

	[CompilerGenerated]
	public ImageView get_PackImage() { }

	[CompilerGenerated]
	private TextLabel<MoneyFloat> get_PriceBeforeDiscountLabel() { }

	[CompilerGenerated]
	private TextLabel<String>[] get_PriceLabel() { }

	[CompilerGenerated]
	private void set_BaseCryptoCoinsCountLabel(TextLabel<Money>[] value) { }

	[CompilerGenerated]
	private void set_BonusCryptoCoinsCountLabel(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_BonusCryptoState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_BuyPackButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_DiscountLabel(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_DiscountState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_MainCryptoCoinsCountLabel(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_PackImage(ImageView value) { }

	[CompilerGenerated]
	private void set_PriceBeforeDiscountLabel(TextLabel<MoneyFloat> value) { }

	[CompilerGenerated]
	private void set_PriceLabel(TextLabel<String>[] value) { }

	public void SetCryptoCount(int baseCryptoCoinsCount, int bonusCryptoCoinsCount) { }

	public void SetPrice(string priceText, float discountPercent) { }

}

