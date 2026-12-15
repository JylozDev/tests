namespace Game.Global;

public class RealmEntry : IEquatable<RealmEntry>
{
	[CompilerGenerated]
	private readonly string <Region>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Realm>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Name1st>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <Name2nd>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly RealmOccupancy <Occupancy>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly long <StartTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly RealmVersion <Version>k__BackingField; //Field offset: 0x30

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public int Name1st
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Name2nd
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RealmOccupancy Occupancy
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Realm
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Region
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public RealmVersion Version
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RealmEntry(string Region, int Realm, int Name1st, int Name2nd, RealmOccupancy Occupancy, long StartTs, RealmVersion Version) { }

	[CompilerGenerated]
	protected RealmEntry(RealmEntry original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override RealmEntry <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Region, out int Realm, out int Name1st, out int Name2nd, out RealmOccupancy Occupancy, out long StartTs, out RealmVersion Version) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(RealmEntry other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_Name1st() { }

	[CompilerGenerated]
	public int get_Name2nd() { }

	[CompilerGenerated]
	public RealmOccupancy get_Occupancy() { }

	[CompilerGenerated]
	public int get_Realm() { }

	[CompilerGenerated]
	public string get_Region() { }

	[CompilerGenerated]
	public long get_StartTs() { }

	[CompilerGenerated]
	public RealmVersion get_Version() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(RealmEntry left, RealmEntry right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(RealmEntry left, RealmEntry right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Name1st(int value) { }

	[CompilerGenerated]
	public void set_Name2nd(int value) { }

	[CompilerGenerated]
	public void set_Occupancy(RealmOccupancy value) { }

	[CompilerGenerated]
	public void set_Realm(int value) { }

	[CompilerGenerated]
	public void set_Region(string value) { }

	[CompilerGenerated]
	public void set_StartTs(long value) { }

	[CompilerGenerated]
	public void set_Version(RealmVersion value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

