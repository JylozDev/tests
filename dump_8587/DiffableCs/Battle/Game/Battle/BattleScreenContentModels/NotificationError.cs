namespace Game.Battle.BattleScreenContentModels;

public class NotificationError
{
	internal enum Type : int
	{
		None = 0,
		NotFound = 1,
		SameSpace = 2,
		NotEnoughSpace = 3,
		UnableToPerformAction = 4,
		NotEnoughMoney = 5,
		UnablePutToVehicleLoot = 6,
		SellEquipWithContent = 7,
		AlreadyContainsSameTypeModule = 8,
		ImpossibleExchange = 9,
		HasNotBankAccount = 10,
	}

	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NotEnoughSpace>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <UnableToPerformAction>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NotEnoughMoney>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NotEnoughCoins>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <UnablePutToVehicleLoot>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SellEquipWithContent>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NotFoundChargableItem>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <AlreadyContainsSameTypeModule>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ImpossibleExchange>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ConsumableItemEmpty>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NeedOpenBankAccount>k__BackingField; //Field offset: 0x60

	public private LocalizedString AlreadyContainsSameTypeModule
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ConsumableItemEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ImpossibleExchange
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NeedOpenBankAccount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NotEnoughCoins
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NotEnoughMoney
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NotEnoughSpace
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NotFoundChargableItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString SellEquipWithContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString UnablePutToVehicleLoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString UnableToPerformAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NotificationError() { }

	[CompilerGenerated]
	public LocalizedString get_AlreadyContainsSameTypeModule() { }

	[CompilerGenerated]
	public LocalizedString get_ConsumableItemEmpty() { }

	[CompilerGenerated]
	public LocalizedString get_ImpossibleExchange() { }

	[CompilerGenerated]
	public LocalizedString get_NeedOpenBankAccount() { }

	[CompilerGenerated]
	public LocalizedString get_NotEnoughCoins() { }

	[CompilerGenerated]
	public LocalizedString get_NotEnoughMoney() { }

	[CompilerGenerated]
	public LocalizedString get_NotEnoughSpace() { }

	[CompilerGenerated]
	public LocalizedString get_NotFoundChargableItem() { }

	[CompilerGenerated]
	public LocalizedString get_SellEquipWithContent() { }

	[CompilerGenerated]
	public LocalizedString get_UnablePutToVehicleLoot() { }

	[CompilerGenerated]
	public LocalizedString get_UnableToPerformAction() { }

	public string GetErrorText(Type errorType) { }

	[CompilerGenerated]
	private void set_AlreadyContainsSameTypeModule(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ConsumableItemEmpty(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ImpossibleExchange(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NeedOpenBankAccount(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotEnoughCoins(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotEnoughMoney(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotEnoughSpace(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotFoundChargableItem(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SellEquipWithContent(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UnablePutToVehicleLoot(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UnableToPerformAction(LocalizedString value) { }

}

