namespace System.Text.Json.Serialization.Metadata;

[IsReadOnly]
internal struct PropertyRef : IEquatable<PropertyRef>
{
	public readonly ulong Key; //Field offset: 0x0
	public readonly JsonPropertyInfo Info; //Field offset: 0x8
	public readonly Byte[] Utf8PropertyName; //Field offset: 0x10

	public PropertyRef(ulong key, JsonPropertyInfo info, Byte[] utf8PropertyName) { }

	public override bool Equals(PropertyRef other) { }

	public virtual bool Equals(object obj) { }

	public bool Equals(ReadOnlySpan<Byte> propertyName, ulong key) { }

	public virtual int GetHashCode() { }

	public static ulong GetKey(ReadOnlySpan<Byte> name) { }

}

