namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
public static class HasExtraExtensions
{

	[Extension]
	[NullableContext(1)]
	public static void SetExtras(IHasExtra hasExtra, IEnumerable<KeyValuePair`2<String, Object>> values) { }

}

