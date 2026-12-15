namespace Models.Utils.SerializeReferences;

public static class ReferencesHash
{
	private static readonly HashAlgorithm _md5; //Field offset: 0x0

	private static ReferencesHash() { }

	public static bool Check(string hash, Byte[] bytes) { }

	public static string Compute(Byte[] bytes) { }

}

