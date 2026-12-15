namespace Framework.Network.Compression;

[AttributeUsage(AttributeTargets::Method (64))]
[Nullable(0)]
[NullableContext(1)]
internal class MonoPInvokeCallbackAttribute : Attribute
{
	[CompilerGenerated]
	private readonly Type <DelegateType>k__BackingField; //Field offset: 0x10

	public Type DelegateType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MonoPInvokeCallbackAttribute(Type delegateType) { }

	[CompilerGenerated]
	public Type get_DelegateType() { }

}

