namespace DevToDev.Core.Internal.Networks;

internal sealed class RequestHeader
{
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Value>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsNeedBase64Encode>k__BackingField; //Field offset: 0x20

	public bool IsNeedBase64Encode
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RequestHeader(string key, string value, bool isNeedBase64Encode) { }

	[CompilerGenerated]
	public bool get_IsNeedBase64Encode() { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public string get_Value() { }

}

