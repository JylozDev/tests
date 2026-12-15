namespace Models.Models.CargoExchangeWorkbenchSlot;

public class CargoExchangeWorkbenchSlotModel : ICargoWorkbenchSlotModel
{
	private readonly CargoExchangeWorkbenchSlotData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoExchangeWorkbenchSlotDescription <SlotDescription>k__BackingField; //Field offset: 0x18

	public CargoDescription CargoDescription
	{
		 get { } //Length: 79
	}

	public int CumulativePoints
	{
		 get { } //Length: 79
	}

	public override long EndTs
	{
		 get { } //Length: 79
	}

	public bool IsCargoExchanged
	{
		 get { } //Length: 245
	}

	public override bool IsEmpty
	{
		 get { } //Length: 92
	}

	public CargoExchangeWorkbenchSlotDescription SlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchSlotModel(CargoExchangeWorkbenchSlotDescription description, CargoExchangeWorkbenchSlotData data) { }

	public bool CanExchangeCargo(long now) { }

	public void ExchangeCargo(CargoDescription cargo, int cumulativePoints) { }

	public CargoDescription get_CargoDescription() { }

	public int get_CumulativePoints() { }

	public override long get_EndTs() { }

	public bool get_IsCargoExchanged() { }

	public override bool get_IsEmpty() { }

	[CompilerGenerated]
	public CargoExchangeWorkbenchSlotDescription get_SlotDescription() { }

	public override bool InProcess(long time) { }

	public void Reset() { }

	public void Start(CargoDescription cargo, long endTs, int cumulativePoints) { }

}

