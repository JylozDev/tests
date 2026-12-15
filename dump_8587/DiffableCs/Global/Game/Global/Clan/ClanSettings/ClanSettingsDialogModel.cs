namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsDialogModel : ScreenModel
{
	[CompilerGenerated]
	private bool <ShowClanDialogAfterClose>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Tag>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ClanLanguageDescription <Language>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ClanEnterTypeDescription <EnterType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsNameValid>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsTagValid>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	private string <OccupiedTag>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <OccupiedName>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private int <PagesCount>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private int <CurrentPage>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private int <EmblemIndex>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private ClanEmblemDescription <Emblem>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <IsClanCreating>k__BackingField; //Field offset: 0x78

	public int CurrentPage
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private ClanEmblemDescription Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int EmblemIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ClanEnterTypeDescription EnterType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsClanCreating
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsNameValid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsTagValid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ClanLanguageDescription Language
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string OccupiedName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string OccupiedTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int PagesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private bool ShowClanDialogAfterClose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public string Tag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanSettingsDialogModel() { }

	[CompilerGenerated]
	public int get_CurrentPage() { }

	[CompilerGenerated]
	public string get_Description() { }

	[CompilerGenerated]
	public ClanEmblemDescription get_Emblem() { }

	[CompilerGenerated]
	public int get_EmblemIndex() { }

	[CompilerGenerated]
	public ClanEnterTypeDescription get_EnterType() { }

	[CompilerGenerated]
	public bool get_IsClanCreating() { }

	[CompilerGenerated]
	public bool get_IsNameValid() { }

	[CompilerGenerated]
	public bool get_IsTagValid() { }

	[CompilerGenerated]
	public ClanLanguageDescription get_Language() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_OccupiedName() { }

	[CompilerGenerated]
	public string get_OccupiedTag() { }

	[CompilerGenerated]
	public int get_PagesCount() { }

	[CompilerGenerated]
	public bool get_ShowClanDialogAfterClose() { }

	[CompilerGenerated]
	public string get_Tag() { }

	public void Open(bool showClanDialogAfterClose) { }

	[CompilerGenerated]
	public void set_CurrentPage(int value) { }

	[CompilerGenerated]
	public void set_Description(string value) { }

	[CompilerGenerated]
	private void set_Emblem(ClanEmblemDescription value) { }

	[CompilerGenerated]
	private void set_EmblemIndex(int value) { }

	[CompilerGenerated]
	public void set_EnterType(ClanEnterTypeDescription value) { }

	[CompilerGenerated]
	public void set_IsClanCreating(bool value) { }

	[CompilerGenerated]
	public void set_IsNameValid(bool value) { }

	[CompilerGenerated]
	public void set_IsTagValid(bool value) { }

	[CompilerGenerated]
	public void set_Language(ClanLanguageDescription value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_OccupiedName(string value) { }

	[CompilerGenerated]
	public void set_OccupiedTag(string value) { }

	[CompilerGenerated]
	public void set_PagesCount(int value) { }

	[CompilerGenerated]
	private void set_ShowClanDialogAfterClose(bool value) { }

	[CompilerGenerated]
	public void set_Tag(string value) { }

	public void SetEmblem(ClanEmblemDescription emblem) { }

	public void SetEmblem(int index) { }

}

