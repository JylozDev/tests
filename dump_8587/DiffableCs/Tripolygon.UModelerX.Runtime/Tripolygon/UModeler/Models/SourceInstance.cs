namespace Tripolygon.UModeler.Models;

internal class SourceInstance
{
	[CompilerGenerated]
	private readonly object <Instance>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x18

	protected BindingFlags BindingFlags
	{
		 get { } //Length: 21
	}

	public object Instance
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SourceInstance(object instance) { }

	public SourceInstance(Type staticType) { }

	protected BindingFlags get_BindingFlags() { }

	[CompilerGenerated]
	public object get_Instance() { }

	[CompilerGenerated]
	public Type get_Type() { }

	public EventInfo GetEventInfo(string eventName) { }

	public FieldInfo GetFieldInfo(string fieldName) { }

	public object GetFieldValue(string fieldName) { }

	public PropertyInfo GetPropertyInfo(string propertyName) { }

	public object GetPropertyValue(string propertyName) { }

	public ValueTuple<SourceInstance, MemberInfo> GetSourceInstance(string sourceName) { }

	public object GetValue(FieldInfo fieldInfo) { }

	public void Invoke(MethodInfo methodInfo, Object[] parameters) { }

}

