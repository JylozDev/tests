namespace Tripolygon.UModelerX.Runtime;

[AttributeUsage(AttributeTargets::Class (4))]
public class PriorityAttribute : Attribute
{
	[CompilerGenerated]
	private readonly int <Priority>k__BackingField; //Field offset: 0x10

	public int Priority
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public PriorityAttribute(int priority) { }

	[CompilerGenerated]
	public int get_Priority() { }

	public static int GetPriority(Type type) { }

	public static int GetPriority(MemberInfo memberInfo) { }

}

