namespace System.Text.Json.Serialization.Metadata;

internal sealed class PropertyRefCacheBuilder
{
	private readonly List<PropertyRef> _propertyRefs; //Field offset: 0x10
	private readonly HashSet<PropertyRef> _added; //Field offset: 0x18
	public readonly PropertyRef[] OriginalCache; //Field offset: 0x20

	public int TotalCount
	{
		 get { } //Length: 72
	}

	public PropertyRefCacheBuilder(PropertyRef[] originalCache) { }

	public int get_TotalCount() { }

	public PropertyRef[] ToArray() { }

	public void TryAdd(PropertyRef propertyRef) { }

}

