namespace Models.Data;

public class SettlementAddressData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<SectorDescription> <Sector>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<SettlementDescription> <Settlement>k__BackingField; //Field offset: 0x28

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

	public SettlementAddressData() { }

	[CompilerGenerated]
	public IPrimitiveData<SectorDescription> get_Sector() { }

	[CompilerGenerated]
	public IPrimitiveData<SettlementDescription> get_Settlement() { }

}

