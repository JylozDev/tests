namespace Game.Global.PlayerPrefsFile;

public class RevealContainerPrefsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, IPrimitiveData`1<String>> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<String> <.ctor>b__10_0(int _) { }

	}

	public const int PermanentCapacity = 8; //Field offset: 0x0
	public const int TemporaryCapacity = 64; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RevealId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DictionaryData<Int32, IPrimitiveData`1<String>> <Snapshot>k__BackingField; //Field offset: 0x28

	public static int MaxLenght
	{
		 get { } //Length: 122
	}

	public IPrimitiveData<Int64> RevealId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, IPrimitiveData`1<String>> Snapshot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RevealContainerPrefsData() { }

	public static int get_MaxLenght() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RevealId() { }

	[CompilerGenerated]
	public DictionaryData<Int32, IPrimitiveData`1<String>> get_Snapshot() { }

}

