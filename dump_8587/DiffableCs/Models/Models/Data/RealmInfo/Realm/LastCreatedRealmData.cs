namespace Models.Data.RealmInfo.Realm;

public class LastCreatedRealmData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Id>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<RealmTypeDescription> <Type>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly RealmNameData <Name>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <StartTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<RealmVersion> <Version>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<Int32> Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmNameData Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RealmTypeDescription> Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RealmVersion> Version
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LastCreatedRealmData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Id() { }

	[CompilerGenerated]
	public RealmNameData get_Name() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_StartTs() { }

	[CompilerGenerated]
	public IPrimitiveData<RealmTypeDescription> get_Type() { }

	[CompilerGenerated]
	public IPrimitiveData<RealmVersion> get_Version() { }

}

