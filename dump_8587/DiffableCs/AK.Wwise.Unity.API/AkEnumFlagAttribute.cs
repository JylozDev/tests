//Type is in global namespace

[AttributeUsage(AttributeTargets::Field (256), Inherited = True)]
public class AkEnumFlagAttribute : PropertyAttribute
{
	public Type Type; //Field offset: 0x18

	public AkEnumFlagAttribute(Type type) { }

}

