namespace Models.References;

[BinarySerializable]
public class ReliableNotificationDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsRealmScoped>k__BackingField; //Field offset: 0x20

	public bool IsRealmScoped
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReliableNotificationDescription(string id, int index, bool isRealmScoped) { }

	[CompilerGenerated]
	public bool get_IsRealmScoped() { }

}

