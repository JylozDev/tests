namespace DevToDev.Core.External.Modules.UserCard;

internal class UserCardKeyDescription
{
	public Type Type; //Field offset: 0x10
	public string TypeName; //Field offset: 0x18

	public UserCardKeyDescription(Type type) { }

	public UserCardKeyDescription(Type type, string typeName) { }

}

