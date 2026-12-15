namespace Models.References.Realm;

[BinarySerializable]
public class RealmConfig : IEquatable<RealmConfig>
{
	[CompilerGenerated]
	private readonly Dictionary<String, RealmRegionConfig> <RegionConfigs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <RealmsListExpiringResource>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <SearchRealmByIdExpiringResource>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public ExpiringResourceDescription RealmsListExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Dictionary<String, RealmRegionConfig> RegionConfigs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ExpiringResourceDescription SearchRealmByIdExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealmConfig(Dictionary<String, RealmRegionConfig> RegionConfigs, ExpiringResourceDescription RealmsListExpiringResource, ExpiringResourceDescription SearchRealmByIdExpiringResource) { }

	[CompilerGenerated]
	protected RealmConfig(RealmConfig original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override RealmConfig <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Dictionary<String, RealmRegionConfig>& RegionConfigs, out ExpiringResourceDescription RealmsListExpiringResource, out ExpiringResourceDescription SearchRealmByIdExpiringResource) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(RealmConfig other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_RealmsListExpiringResource() { }

	[CompilerGenerated]
	public Dictionary<String, RealmRegionConfig> get_RegionConfigs() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_SearchRealmByIdExpiringResource() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(RealmConfig left, RealmConfig right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(RealmConfig left, RealmConfig right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_RealmsListExpiringResource(ExpiringResourceDescription value) { }

	[CompilerGenerated]
	public void set_RegionConfigs(Dictionary<String, RealmRegionConfig> value) { }

	[CompilerGenerated]
	public void set_SearchRealmByIdExpiringResource(ExpiringResourceDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

