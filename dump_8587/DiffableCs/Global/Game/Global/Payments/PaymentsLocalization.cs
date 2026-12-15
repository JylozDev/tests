namespace Game.Global.Payments;

[CreateAssetMenu(fileName = "PaymentsLocalization", menuName = "ScriptableObjects/Localizations/PaymentsLocalization")]
public class PaymentsLocalization : ScriptableObject
{
	[CompilerGenerated]
	[Header("Purchase Delivered")]
	[SerializeField]
	private LocalizedString <PurchaseCompletedTitle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <CryptoCoinsPurchasedDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <PurchaseDeliveredAccept>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Processing Dialog")]
	[SerializeField]
	private Text <ProcessingDescription>k__BackingField; //Field offset: 0x30

	public private Text CryptoCoinsPurchasedDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text ProcessingDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString PurchaseCompletedTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString PurchaseDeliveredAccept
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PaymentsLocalization() { }

	[CompilerGenerated]
	public Text get_CryptoCoinsPurchasedDescription() { }

	[CompilerGenerated]
	public Text get_ProcessingDescription() { }

	[CompilerGenerated]
	public LocalizedString get_PurchaseCompletedTitle() { }

	[CompilerGenerated]
	public LocalizedString get_PurchaseDeliveredAccept() { }

	[CompilerGenerated]
	private void set_CryptoCoinsPurchasedDescription(Text value) { }

	[CompilerGenerated]
	private void set_ProcessingDescription(Text value) { }

	[CompilerGenerated]
	private void set_PurchaseCompletedTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_PurchaseDeliveredAccept(LocalizedString value) { }

}

