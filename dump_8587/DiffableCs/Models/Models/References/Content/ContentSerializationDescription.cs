namespace Models.References.Content;

public static class ContentSerializationDescription
{
	private static readonly ArrayAsyncSerializerSettings _intArrayAsyncSettings; //Field offset: 0x0
	private static readonly ArrayAsyncSerializerSettings _floatArrayAsyncSettings; //Field offset: 0xC
	private static readonly ArrayAsyncSerializerSettings _byteArrayAsyncSettings; //Field offset: 0x18
	private static readonly ArrayAsyncSerializerSettings _hullAsyncSettings; //Field offset: 0x24
	private static readonly ArrayAsyncSerializerSettings _referenceAsyncSettings; //Field offset: 0x30
	public static readonly PhysicsDataSerializationAsyncSettings StaticGeometrySerializationAsyncSettings; //Field offset: 0x3C
	public static readonly RandomStaticGeometrySerializationAsyncSettings RandomStaticGeometrySerializationAsyncSettings; //Field offset: 0x31C
	public static readonly BlendTreeNodeAsyncSerializerSettings AnimationsSerializationAsyncSettings; //Field offset: 0x360

	private static ContentSerializationDescription() { }

}

