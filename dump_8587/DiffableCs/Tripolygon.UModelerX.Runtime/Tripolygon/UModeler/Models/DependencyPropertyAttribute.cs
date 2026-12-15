namespace Tripolygon.UModeler.Models;

[AttributeUsage(192, AllowMultiple = True)]
public sealed class DependencyPropertyAttribute : DependencyAttributeBase
{
	[CompilerGenerated]
	private readonly string <SourceName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Type <StaticType>k__BackingField; //Field offset: 0x28

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string SourceName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal Type StaticType
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public virtual object TypeId
	{
		 get { } //Length: 65
	}

	public DependencyPropertyAttribute(string propertyName) { }

	public DependencyPropertyAttribute(string sourceName, string propertyName) { }

	public DependencyPropertyAttribute(Type staticType, string propertyName) { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	[CompilerGenerated]
	public string get_SourceName() { }

	[CompilerGenerated]
	internal Type get_StaticType() { }

	public virtual object get_TypeId() { }

}

