namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct InterfaceImplementation
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private InterfaceImplementationHandle Handle
	{
		private get { } //Length: 4
	}

	public EntityHandle Interface
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal InterfaceImplementation(MetadataReader reader, InterfaceImplementationHandle handle) { }

	private InterfaceImplementationHandle get_Handle() { }

	public EntityHandle get_Interface() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

