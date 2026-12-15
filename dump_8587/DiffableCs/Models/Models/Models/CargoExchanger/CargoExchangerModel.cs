namespace Models.Models.CargoExchanger;

public class CargoExchangerModel
{
	private readonly CargoExchangerData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationCargoExchangerDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPositionModel <InteractPositionModel>k__BackingField; //Field offset: 0x20

	public int CashAmount
	{
		 get { } //Length: 79
	}

	public LocationCargoExchangerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPositionModel InteractPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int PutCargoQueueLength
	{
		 get { } //Length: 77
	}

	public CargoExchangerModel(LocationCargoExchangerDescription description, CargoExchangerData data) { }

	[CompilerGenerated]
	private bool <CheckExchange>b__14_0(CargoDescription cargoDescription) { }

	public void AddCargo(CargoDescription cargoDescription) { }

	public void Arrest() { }

	public bool CheckAddCargo() { }

	public bool CheckArrest() { }

	public bool CheckExchange() { }

	public bool CheckTakeCash() { }

	public void Exchange(int amount) { }

	public int get_CashAmount() { }

	[CompilerGenerated]
	public LocationCargoExchangerDescription get_Description() { }

	[CompilerGenerated]
	public IPositionModel get_InteractPositionModel() { }

	public int get_PutCargoQueueLength() { }

	public int GetAllCargosCount() { }

	public int GetCargoCount(CargoDescription cargoDescription) { }

	public CargoDescription GetCargoFromQueue(int index) { }

	public void TakeCash(int amount) { }

}

