namespace System.Data.Common;

[AttributeUsage(AttributeTargets::Property (128), AllowMultiple = False, Inherited = True)]
public sealed class DbProviderSpecificTypePropertyAttribute : Attribute
{
	[CompilerGenerated]
	private readonly bool <IsProviderSpecificTypeProperty>k__BackingField; //Field offset: 0x10

	public DbProviderSpecificTypePropertyAttribute(bool isProviderSpecificTypeProperty) { }

}

