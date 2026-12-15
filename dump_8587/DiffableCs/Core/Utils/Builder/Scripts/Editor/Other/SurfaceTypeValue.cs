namespace Utils.Builder.Scripts.Editor.Other;

public class SurfaceTypeValue
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FieldInfo, Boolean> <>9__4_0; //Field offset: 0x8
		public static Func<FieldInfo, Int32> <>9__4_1; //Field offset: 0x10
		public static Func<FieldInfo, Boolean> <>9__6_0; //Field offset: 0x18
		public static Func<FieldInfo, String> <>9__6_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <get_Names>b__6_0(FieldInfo fi) { }

		internal string <get_Names>b__6_1(FieldInfo c) { }

		internal bool <get_Values>b__4_0(FieldInfo fi) { }

		internal int <get_Values>b__4_1(FieldInfo c) { }

	}

	private static Int32[] _values; //Field offset: 0x0
	private static String[] _names; //Field offset: 0x8
	public byte Value; //Field offset: 0x10

	public static String[] Names
	{
		 get { } //Length: 719
	}

	public static Int32[] Values
	{
		 get { } //Length: 712
	}

	public SurfaceTypeValue() { }

	public static String[] get_Names() { }

	public static Int32[] get_Values() { }

	public static string GetName(int value) { }

}

