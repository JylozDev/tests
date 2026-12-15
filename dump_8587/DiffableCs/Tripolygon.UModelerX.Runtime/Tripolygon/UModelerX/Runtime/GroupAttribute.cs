namespace Tripolygon.UModelerX.Runtime;

[AttributeUsage(AttributeTargets::Class (4))]
public class GroupAttribute : Attribute
{
	public const string Basic = "Basic"; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Group>k__BackingField; //Field offset: 0x10

	public string Group
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GroupAttribute(object group) { }

	[CompilerGenerated]
	public string get_Group() { }

	public static string GetGroup(Type type) { }

}

