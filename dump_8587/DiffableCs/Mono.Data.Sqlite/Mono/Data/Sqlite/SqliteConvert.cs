namespace Mono.Data.Sqlite;

public abstract class SqliteConvert
{
	private static String[] _datetimeFormats; //Field offset: 0x0
	private static Encoding _utf8; //Field offset: 0x8
	private static Type[] _affinitytotype; //Field offset: 0x10
	private static DbType[] _typetodbtype; //Field offset: 0x18
	private static Int32[] _dbtypetocolumnsize; //Field offset: 0x20
	private static Object[] _dbtypetonumericprecision; //Field offset: 0x28
	private static Object[] _dbtypetonumericscale; //Field offset: 0x30
	private static SQLiteTypeNames[] _dbtypeNames; //Field offset: 0x38
	private static Type[] _dbtypeToType; //Field offset: 0x40
	private static TypeAffinity[] _typecodeAffinities; //Field offset: 0x48
	private static SQLiteTypeNames[] _typeNames; //Field offset: 0x50
	[CompilerGenerated]
	private static Dictionary<String, Int32> <>f__switch$map0; //Field offset: 0x58
	internal SQLiteDateFormats _datetimeFormat; //Field offset: 0x10

	private static SqliteConvert() { }

	internal SqliteConvert(SQLiteDateFormats fmt) { }

	internal static int DbTypeToColumnSize(DbType typ) { }

	internal static object DbTypeToNumericPrecision(DbType typ) { }

	internal static object DbTypeToNumericScale(DbType typ) { }

	internal static Type DbTypeToType(DbType typ) { }

	internal static string DbTypeToTypeName(DbType typ) { }

	public static String[] Split(string source, char separator) { }

	internal static Type SQLiteTypeToType(SQLiteType t) { }

	public static bool ToBoolean(string source) { }

	internal DateTime ToDateTime(IntPtr ptr, int len) { }

	public DateTime ToDateTime(double julianDay) { }

	public DateTime ToDateTime(string dateText) { }

	public double ToJulianDay(DateTime value) { }

	public string ToString(DateTime dateValue) { }

	public override string ToString(IntPtr nativestring, int nativestringlen) { }

	public Byte[] ToUTF8(DateTime dateTimeValue) { }

	public static Byte[] ToUTF8(string sourceText) { }

	internal static DbType TypeNameToDbType(string Name) { }

	internal static TypeAffinity TypeToAffinity(Type typ) { }

	internal static DbType TypeToDbType(Type typ) { }

	public static string UTF8ToString(IntPtr nativestring, int nativestringlen) { }

}

