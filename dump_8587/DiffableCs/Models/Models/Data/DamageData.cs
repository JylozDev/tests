namespace Models.Data;

public class DamageData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, HitData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal HitData <.ctor>b__0_0(int _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <DamageTickIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DictionaryData<Int32, HitData> <Hits>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int64> DamageTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, HitData> Hits
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DamageData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_DamageTickIndex() { }

	[CompilerGenerated]
	public DictionaryData<Int32, HitData> get_Hits() { }

}

