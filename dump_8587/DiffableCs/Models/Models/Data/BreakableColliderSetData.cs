namespace Models.Data;

public class BreakableColliderSetData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LocationBreakableColliderDescription, IPrimitiveData`1<Boolean>> <>9__0_0; //Field offset: 0x8
		public static Func<Int32, BreakableColliderHitData> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Boolean> <.ctor>b__0_0(LocationBreakableColliderDescription _) { }

		internal BreakableColliderHitData <.ctor>b__0_1(int _) { }

	}

	[CompilerGenerated]
	private readonly BreakableColliderSetDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationBreakableColliderDescription, IPrimitiveData`1<Boolean>> <Broken>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DictionaryData<Int32, BreakableColliderHitData> <Hits>k__BackingField; //Field offset: 0x30

	public ReferenceMapData<LocationBreakableColliderDescription, IPrimitiveData`1<Boolean>> Broken
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderSetDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, BreakableColliderHitData> Hits
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderSetData(BreakableColliderSetDescription description) { }

	[CompilerGenerated]
	public ReferenceMapData<LocationBreakableColliderDescription, IPrimitiveData`1<Boolean>> get_Broken() { }

	[CompilerGenerated]
	public BreakableColliderSetDescription get_Description() { }

	[CompilerGenerated]
	public DictionaryData<Int32, BreakableColliderHitData> get_Hits() { }

}

