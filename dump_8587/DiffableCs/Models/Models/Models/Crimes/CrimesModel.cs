namespace Models.Models.Crimes;

public class CrimesModel
{
	private const int _counterMaxValue = 2147483647; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CrimeCounterModel <KillsCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CrimeCounterModel <ExchangedCargoCount>k__BackingField; //Field offset: 0x18

	public CrimeCounterModel ExchangedCargoCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CrimeCounterModel KillsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CrimesModel(CrimesData data) { }

	public void Clear() { }

	[CompilerGenerated]
	public CrimeCounterModel get_ExchangedCargoCount() { }

	[CompilerGenerated]
	public CrimeCounterModel get_KillsCount() { }

}

