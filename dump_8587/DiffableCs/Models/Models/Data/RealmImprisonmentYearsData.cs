namespace Models.Data;

public class RealmImprisonmentYearsData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Years>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RealmStartTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<RealmVersion> <RealmVersion>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Int64> RealmStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RealmVersion> RealmVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Years
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmImprisonmentYearsData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RealmStartTs() { }

	[CompilerGenerated]
	public IPrimitiveData<RealmVersion> get_RealmVersion() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Years() { }

}

