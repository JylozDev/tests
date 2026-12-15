namespace Epic.OnlineServices.Sessions;

public struct SessionModificationAddAttributeOptions
{
	[CompilerGenerated]
	private Nullable<AttributeData> <SessionAttribute>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private SessionAttributeAdvertisementType <AdvertisementType>k__BackingField; //Field offset: 0x48

	public SessionAttributeAdvertisementType AdvertisementType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<AttributeData> SessionAttribute
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 44
		[CompilerGenerated]
		 set { } //Length: 51
	}

	[CompilerGenerated]
	[IsReadOnly]
	public SessionAttributeAdvertisementType get_AdvertisementType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<AttributeData> get_SessionAttribute() { }

	[CompilerGenerated]
	public void set_AdvertisementType(SessionAttributeAdvertisementType value) { }

	[CompilerGenerated]
	public void set_SessionAttribute(Nullable<AttributeData> value) { }

}

