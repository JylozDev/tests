namespace Models.References.Cargo;

[BinarySerializable]
public class CargoDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly RarityItem <Rare>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <TakeTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <ArrestCoinsReward>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <ExchangeCoinsReward>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly Func<CargoWorkbenchTypeDescription> <OpenWorkbenchTypeFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly long <OpenTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly CargoCarryType <CarryType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <BreakBreakableCollidersOnFalling>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	private readonly int <ExchangeCumulativePoints>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly long <ExchangeTime>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Func<CargoDescription> <ExchangeCargoFunc>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Func<CargoDescription> <ImprovedExchangeCargoFunc>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Func<CumulativeCargoDescription> <CumulativeCargoFunc>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<CargoProductionWorkbenchRecipeDescription> <CargoProductionWorkbenchRecipeFunc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchTypeDescription> <CargoChargeWorkbenchTypeFunc>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Func<ChargedCargoCollectRewardDescription> <ChargedCargoCollectRewardFunc>k__BackingField; //Field offset: 0x80

	public int ArrestCoinsReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool BreakBreakableCollidersOnFalling
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CanBeExchanged
	{
		 get { } //Length: 49
	}

	public bool CanPutInChargeWorkbench
	{
		 get { } //Length: 49
	}

	public CargoChargeWorkbenchTypeDescription CargoChargeWorkbenchType
	{
		 get { } //Length: 37
	}

	public Func<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchRecipeDescription CargoProductionWorkbenchRecipe
	{
		 get { } //Length: 37
	}

	public Func<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchRecipeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoCarryType CarryType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChargedCargoCollectRewardDescription ChargedCargoCollectReward
	{
		 get { } //Length: 40
	}

	public Func<ChargedCargoCollectRewardDescription> ChargedCargoCollectRewardFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool ContainsRecipeForCargoProductionWorkbench
	{
		 get { } //Length: 49
	}

	public CumulativeCargoDescription CumulativeCargo
	{
		 get { } //Length: 37
	}

	public Func<CumulativeCargoDescription> CumulativeCargoFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoDescription ExchangeCargo
	{
		 get { } //Length: 37
	}

	public Func<CargoDescription> ExchangeCargoFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ExchangeCoinsReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ExchangeCumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long ExchangeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasChargedCargoCollectReward
	{
		 get { } //Length: 52
	}

	public CargoDescription ImprovedExchangeCargo
	{
		 get { } //Length: 37
	}

	public Func<CargoDescription> ImprovedExchangeCargoFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsCumulative
	{
		 get { } //Length: 49
	}

	public long OpenTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoWorkbenchTypeDescription OpenWorkbenchType
	{
		 get { } //Length: 37
	}

	public Func<CargoWorkbenchTypeDescription> OpenWorkbenchTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RarityItem Rare
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long TakeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoDescription(string id, int index, RarityItem rare, long takeTime, int arrestCoinsReward, int exchangeCoinsReward, Func<CargoWorkbenchTypeDescription> openWorkbenchTypeFunc, long openTime, CargoCarryType carryType, bool breakBreakableCollidersOnFalling, int exchangeCumulativePoints, long exchangeTime, Func<CargoDescription> exchangeCargoFunc, Func<CargoDescription> improvedExchangeCargoFunc, Func<CumulativeCargoDescription> cumulativeCargoFunc, Func<CargoProductionWorkbenchRecipeDescription> cargoProductionWorkbenchRecipeFunc, Func<CargoChargeWorkbenchTypeDescription> cargoChargeWorkbenchTypeFunc, Func<ChargedCargoCollectRewardDescription> chargedCargoCollectRewardFunc) { }

	[CompilerGenerated]
	public int get_ArrestCoinsReward() { }

	[CompilerGenerated]
	public bool get_BreakBreakableCollidersOnFalling() { }

	public bool get_CanBeExchanged() { }

	public bool get_CanPutInChargeWorkbench() { }

	public CargoChargeWorkbenchTypeDescription get_CargoChargeWorkbenchType() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchTypeDescription> get_CargoChargeWorkbenchTypeFunc() { }

	public CargoProductionWorkbenchRecipeDescription get_CargoProductionWorkbenchRecipe() { }

	[CompilerGenerated]
	public Func<CargoProductionWorkbenchRecipeDescription> get_CargoProductionWorkbenchRecipeFunc() { }

	[CompilerGenerated]
	public CargoCarryType get_CarryType() { }

	public ChargedCargoCollectRewardDescription get_ChargedCargoCollectReward() { }

	[CompilerGenerated]
	public Func<ChargedCargoCollectRewardDescription> get_ChargedCargoCollectRewardFunc() { }

	public bool get_ContainsRecipeForCargoProductionWorkbench() { }

	public CumulativeCargoDescription get_CumulativeCargo() { }

	[CompilerGenerated]
	public Func<CumulativeCargoDescription> get_CumulativeCargoFunc() { }

	public CargoDescription get_ExchangeCargo() { }

	[CompilerGenerated]
	public Func<CargoDescription> get_ExchangeCargoFunc() { }

	[CompilerGenerated]
	public int get_ExchangeCoinsReward() { }

	[CompilerGenerated]
	public int get_ExchangeCumulativePoints() { }

	[CompilerGenerated]
	public long get_ExchangeTime() { }

	public bool get_HasChargedCargoCollectReward() { }

	public CargoDescription get_ImprovedExchangeCargo() { }

	[CompilerGenerated]
	public Func<CargoDescription> get_ImprovedExchangeCargoFunc() { }

	public bool get_IsCumulative() { }

	[CompilerGenerated]
	public long get_OpenTime() { }

	public CargoWorkbenchTypeDescription get_OpenWorkbenchType() { }

	[CompilerGenerated]
	public Func<CargoWorkbenchTypeDescription> get_OpenWorkbenchTypeFunc() { }

	[CompilerGenerated]
	public RarityItem get_Rare() { }

	[CompilerGenerated]
	public long get_TakeTime() { }

}

