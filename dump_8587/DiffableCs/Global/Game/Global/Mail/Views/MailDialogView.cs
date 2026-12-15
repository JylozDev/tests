namespace Game.Global.Mail.Views;

public class MailDialogView : MonoBehaviour
{
	internal enum CurrencyContainerState : int
	{
		HasCurrency = 0,
		NoCurrency = 1,
	}

	internal enum ItemsContainerState : int
	{
		HasItems = 0,
		NoItems = 1,
	}

	internal enum MailListState : int
	{
		Normal = 0,
		Empty = 1,
		Full = 2,
	}

	internal enum MailRealmState : int
	{
		NotInRealm = 0,
		InRealm = 1,
	}

	internal enum ReceivedState : int
	{
		NotReceived = 0,
		Received = 1,
	}

	[CompilerGenerated]
	[Header("Root Container")]
	[SerializeField]
	private ClickButtonView <CloseButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<MailListState> <MailListStateValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Messages Container")]
	[SerializeField]
	private TextLabel<Int32, Int32> <MailboxCapacityCounter>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <MessagesScrollRect>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Transform <MessagesContainer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <DeleteReadMailButton>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Current Message Container")]
	[SerializeField]
	private GameObject <SelectedMailContainer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ClaimButton>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <RemoveButton>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <MessageTitleText>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <MessageText>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private LocalizedDateView <MessageDate>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<MailRealmState> <SelectedMailRealmStateValue>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<CurrencyContainerState> <CurrencyContainerStateValue>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Transform <ItemsErrorsContainer>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <CurrentMessageScrollRect>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[Header("Currency Amount")]
	[SerializeField]
	private MailDialogCurrencyView <CashAmountView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private MailDialogCurrencyView <CoinsAmountView>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private MailDialogCurrencyView <CryptoCoinsAmountView>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[Header("Items")]
	[SerializeField]
	private EnumStateElement<ItemsContainerState> <ItemsContainerStateValue>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Transform <ItemsContainer>k__BackingField; //Field offset: 0xC0

	public private MailDialogCurrencyView CashAmountView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView ClaimButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView CloseButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MailDialogCurrencyView CoinsAmountView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MailDialogCurrencyView CryptoCoinsAmountView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<CurrencyContainerState> CurrencyContainerStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ScrollRect CurrentMessageScrollRect
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView DeleteReadMailButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform ItemsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<ItemsContainerState> ItemsContainerStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform ItemsErrorsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int32, Int32> MailboxCapacityCounter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<MailListState> MailListStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedDateView MessageDate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MessagesContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrollRect MessagesScrollRect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent MessageText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent MessageTitleText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView RemoveButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SelectedMailContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<MailRealmState> SelectedMailRealmStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public MailDialogView() { }

	[CompilerGenerated]
	public MailDialogCurrencyView get_CashAmountView() { }

	[CompilerGenerated]
	public CompositeButtonView get_ClaimButton() { }

	[CompilerGenerated]
	public ClickButtonView get_CloseButton() { }

	[CompilerGenerated]
	public MailDialogCurrencyView get_CoinsAmountView() { }

	[CompilerGenerated]
	public MailDialogCurrencyView get_CryptoCoinsAmountView() { }

	[CompilerGenerated]
	public EnumStateElement<CurrencyContainerState> get_CurrencyContainerStateValue() { }

	[CompilerGenerated]
	public ScrollRect get_CurrentMessageScrollRect() { }

	[CompilerGenerated]
	public CompositeButtonView get_DeleteReadMailButton() { }

	[CompilerGenerated]
	public Transform get_ItemsContainer() { }

	[CompilerGenerated]
	public EnumStateElement<ItemsContainerState> get_ItemsContainerStateValue() { }

	[CompilerGenerated]
	public Transform get_ItemsErrorsContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_MailboxCapacityCounter() { }

	[CompilerGenerated]
	public EnumStateElement<MailListState> get_MailListStateValue() { }

	[CompilerGenerated]
	public LocalizedDateView get_MessageDate() { }

	[CompilerGenerated]
	public Transform get_MessagesContainer() { }

	[CompilerGenerated]
	public ScrollRect get_MessagesScrollRect() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_MessageText() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_MessageTitleText() { }

	[CompilerGenerated]
	public CompositeButtonView get_RemoveButton() { }

	[CompilerGenerated]
	public GameObject get_SelectedMailContainer() { }

	[CompilerGenerated]
	public EnumStateElement<MailRealmState> get_SelectedMailRealmStateValue() { }

	[CompilerGenerated]
	private void set_CashAmountView(MailDialogCurrencyView value) { }

	[CompilerGenerated]
	private void set_ClaimButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_CloseButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_CoinsAmountView(MailDialogCurrencyView value) { }

	[CompilerGenerated]
	private void set_CryptoCoinsAmountView(MailDialogCurrencyView value) { }

	[CompilerGenerated]
	private void set_CurrencyContainerStateValue(EnumStateElement<CurrencyContainerState> value) { }

	[CompilerGenerated]
	private void set_CurrentMessageScrollRect(ScrollRect value) { }

	[CompilerGenerated]
	private void set_DeleteReadMailButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ItemsContainer(Transform value) { }

	[CompilerGenerated]
	private void set_ItemsContainerStateValue(EnumStateElement<ItemsContainerState> value) { }

	[CompilerGenerated]
	private void set_ItemsErrorsContainer(Transform value) { }

	[CompilerGenerated]
	private void set_MailboxCapacityCounter(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_MailListStateValue(EnumStateElement<MailListState> value) { }

	[CompilerGenerated]
	private void set_MessageDate(LocalizedDateView value) { }

	[CompilerGenerated]
	private void set_MessagesContainer(Transform value) { }

	[CompilerGenerated]
	private void set_MessagesScrollRect(ScrollRect value) { }

	[CompilerGenerated]
	private void set_MessageText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_MessageTitleText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_RemoveButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_SelectedMailContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_SelectedMailRealmStateValue(EnumStateElement<MailRealmState> value) { }

}

