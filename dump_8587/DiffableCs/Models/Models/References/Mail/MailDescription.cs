namespace Models.References.Mail;

[BinarySerializable]
public class MailDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsRealm>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <ExpirationTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsPurchase>k__BackingField; //Field offset: 0x30

	public long ExpirationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPurchase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsRealm
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailDescription(string id, int index, bool isRealm, long expirationTime, bool isPurchase) { }

	[CompilerGenerated]
	public long get_ExpirationTime() { }

	[CompilerGenerated]
	public bool get_IsPurchase() { }

	[CompilerGenerated]
	public bool get_IsRealm() { }

}

