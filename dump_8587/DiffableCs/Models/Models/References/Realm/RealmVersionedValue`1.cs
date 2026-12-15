namespace Models.References.Realm;

public class RealmVersionedValue : IRealmVersionedValue
{
	[CompilerGenerated]
	private readonly RealmVersion <RealmVersion>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <Value>k__BackingField; //Field offset: 0x0

	public override RealmVersion RealmVersion
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public T Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmVersionedValue`1(RealmVersion realmVersion, T value) { }

	[CompilerGenerated]
	public override RealmVersion get_RealmVersion() { }

	[CompilerGenerated]
	public T get_Value() { }

}

