namespace Models.Models.CargoOpenWorkbenchSlot;

public class CargoOpenWorkbenchSlotModel : ICargoWorkbenchSlotModel
{
	private readonly CargoOpenWorkbenchSlotPublicData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoOpenWorkbenchSlotDescription <SlotDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPositionModel <InteractPositionModel>k__BackingField; //Field offset: 0x20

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

	public IPositionModel InteractPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsEmpty
	{
		 get { } //Length: 92
	}

	public bool IsOpen
	{
		 get { } //Length: 245
	}

	public CargoOpenWorkbenchSlotDescription SlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchSlotModel(CargoOpenWorkbenchSlotDescription slotDescription, CargoOpenWorkbenchSlotPublicData data, IPositionModel interactPositionModel) { }

	public CargoDescription get_CargoDescription() { }

	public int get_CumulativePoints() { }

	public override long get_EndTs() { }

	[CompilerGenerated]
	public IPositionModel get_InteractPositionModel() { }

	public override bool get_IsEmpty() { }

	public bool get_IsOpen() { }

	[CompilerGenerated]
	public CargoOpenWorkbenchSlotDescription get_SlotDescription() { }

	public override bool InProcess(long time) { }

	public void Open() { }

	public void Reset() { }

	public void Start(long endTs, CargoDescription cargoDescription, int cumulativePoints) { }

}

