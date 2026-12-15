namespace Models.Data.Clan;

public class RegionUserCreateClanData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEnterTypeDescription> <EnterType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanLanguageDescription> <Language>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEmblemDescription> <Emblem>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Description>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<String> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanEmblemDescription> Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanEnterTypeDescription> EnterType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanLanguageDescription> Language
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionUserCreateClanData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEmblemDescription> get_Emblem() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEnterTypeDescription> get_EnterType() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanLanguageDescription> get_Language() { }

}

