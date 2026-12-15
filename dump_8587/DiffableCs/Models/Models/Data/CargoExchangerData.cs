namespace Models.Data;

public class CargoExchangerData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPrimitiveData`1<CargoDescription>> <>9__0_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<CargoDescription> <.ctor>b__0_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public CargoExchangerConfig cargoExchangerConfig; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal IPrimitiveData<Int32> <.ctor>b__0(CargoDescription _) { }

	}

	[CompilerGenerated]
	private readonly LocationCargoExchangerDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CashAmount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<CargoDescription, IPrimitiveData`1<Int32>> <Cargos>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ListData<IPrimitiveData`1<CargoDescription>> <PutCargoQueue>k__BackingField; //Field offset: 0x38

	public ReferenceMapData<CargoDescription, IPrimitiveData`1<Int32>> Cargos
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> CashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationCargoExchangerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ListData<IPrimitiveData`1<CargoDescription>> PutCargoQueue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangerData(LocationCargoExchangerDescription description) { }

	[CompilerGenerated]
	public ReferenceMapData<CargoDescription, IPrimitiveData`1<Int32>> get_Cargos() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CashAmount() { }

	[CompilerGenerated]
	public LocationCargoExchangerDescription get_Description() { }

	[CompilerGenerated]
	public ListData<IPrimitiveData`1<CargoDescription>> get_PutCargoQueue() { }

}

