namespace Models.References.CargoWorkbench;

public class CargoWorkbenchDescription
{
	[CompilerGenerated]
	private readonly CargoOpenWorkbenchDescription <OpenWorkbenchDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoExchangeWorkbenchDescription <ExchangeWorkbenchDescription>k__BackingField; //Field offset: 0x18

	public CargoExchangeWorkbenchDescription ExchangeWorkbenchDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsExchangeWorkbench
	{
		 get { } //Length: 14
	}

	public bool IsOpenWorkbench
	{
		 get { } //Length: 14
	}

	public CargoOpenWorkbenchDescription OpenWorkbenchDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoWorkbenchDescription(CargoOpenWorkbenchDescription openWorkbenchDescription) { }

	public CargoWorkbenchDescription(CargoExchangeWorkbenchDescription exchangeWorkbenchDescription) { }

	[CompilerGenerated]
	public CargoExchangeWorkbenchDescription get_ExchangeWorkbenchDescription() { }

	public bool get_IsExchangeWorkbench() { }

	public bool get_IsOpenWorkbench() { }

	[CompilerGenerated]
	public CargoOpenWorkbenchDescription get_OpenWorkbenchDescription() { }

	public InventoryItemDescription GetInventoryItem() { }

}

