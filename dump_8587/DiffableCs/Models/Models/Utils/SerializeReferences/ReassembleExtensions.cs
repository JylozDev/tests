namespace Models.Utils.SerializeReferences;

[Extension]
public static class ReassembleExtensions
{

	[Extension]
	public static T2[] Reassemble(T1[] from, Func<T1, T2> convert) { }

	[Extension]
	public static IReadOnlyList<T2> Reassemble(IReadOnlyList<T1> from, Func<T1, T2> convert) { }

	[Extension]
	public static HashSet<T2> Reassemble(HashSet<T1> from, Func<T1, T2> convert) { }

	[Extension]
	public static Dictionary<TKey2, TValue2> Reassemble(IReadOnlyDictionary<TKey1, TValue1> from, Func<TKey1, TKey2> keyConvert, Func<TValue1, TValue2> valueConvert) { }

}

