namespace Models.Data;

public class OwnedSettlementData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <Sector>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<SettlementDescription> <Settlement>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <TaxStartTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<SectorDescription> Sector
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<SettlementDescription> Settlement
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> TaxStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OwnedSettlementData() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_Sector() { }

	[CompilerGenerated]
	public IPrimitiveData<SettlementDescription> get_Settlement() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_TaxStartTs() { }

}

