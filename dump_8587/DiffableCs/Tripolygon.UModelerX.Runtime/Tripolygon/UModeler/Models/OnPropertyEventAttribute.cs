namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Method (64), AllowMultiple = True)]
public abstract class OnPropertyEventAttribute : DependencyAttributeBase
{
	[CompilerGenerated]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x18

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OnPropertyEventAttribute(string propertyName) { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	protected abstract string GetPreferredMethodName(PropertyInfo propertyInfo) { }

	internal string GetPreferredMethodNameInternal(PropertyInfo propertyInfo) { }

}

