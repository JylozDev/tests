namespace Framework.Replication.Provider.Data;

[NullableContext(1)]
public interface IPrimitiveDataProvider
{

	public event PrimitiveDataProviderChangedHandler Changed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsDefault
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_Changed(PrimitiveDataProviderChangedHandler value) { }

	public bool get_IsDefault() { }

	public bool ReadBinary(IBinaryReadStream stream) { }

	[CompilerGenerated]
	public void remove_Changed(PrimitiveDataProviderChangedHandler value) { }

	public bool TryReadValue(IValue value) { }

	public void WriteBinary(IBinaryWriteStream stream) { }

	public void WriteValue(IStream stream) { }

}

