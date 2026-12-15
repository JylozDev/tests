namespace Tripolygon.UModeler.Models;

[AttributeUsage(192, AllowMultiple = True)]
public sealed class DependencyEventAttribute : DependencyAttributeBase
{
	[CompilerGenerated]
	private readonly string <SourceName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <EventName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Type <StaticType>k__BackingField; //Field offset: 0x28

	public string EventName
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

	public DependencyEventAttribute(string eventName) { }

	public DependencyEventAttribute(string sourceName, string eventName) { }

	public DependencyEventAttribute(Type staticType, string eventName) { }

	[CompilerGenerated]
	public string get_EventName() { }

	[CompilerGenerated]
	public string get_SourceName() { }

	[CompilerGenerated]
	internal Type get_StaticType() { }

	public virtual object get_TypeId() { }

}

