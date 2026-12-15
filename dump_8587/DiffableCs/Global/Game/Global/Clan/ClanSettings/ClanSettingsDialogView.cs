namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsDialogView : MonoBehaviour
{
	internal enum State : int
	{
		Create = 0,
		Edit = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private ClanEmblemView <Emblem>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Close>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private StateGroup _state; //Field offset: 0x30
	[SerializeField]
	private StateElementBase _isCreatingState; //Field offset: 0x38
	[CompilerGenerated]
	[Header("Pages")]
	[SerializeField]
	private int <EmblemsPerPage>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Transform <EmblemsContent>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <NextPage>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <PrevPage>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <SelectedPageIndicator>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("Form")]
	[SerializeField]
	private InputFieldWithErrorView <Name>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private InputFieldWithLimitCounterView <NameLimit>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private InputFieldWithErrorView <Tag>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private InputFieldWithLimitCounterView <TagLimit>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private InputFieldWithErrorView <Description>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private InputFieldWithLimitCounterView <DescriptionLimit>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private DropdownView <Language>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private DropdownView <InviteType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[Header("Create & Edit")]
	[SerializeField]
	private CompositeButtonView <CreateAndEdit>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <ButtonText>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private ColorStyleViewDescription <CreateCountStyle>k__BackingField; //Field offset: 0xB8

	public private LocalizeStringEvent ButtonText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView Close
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView CreateAndEdit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ColorStyleViewDescription CreateCountStyle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InputFieldWithErrorView Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InputFieldWithLimitCounterView DescriptionLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanEmblemView Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform EmblemsContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int EmblemsPerPage
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private DropdownView InviteType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DropdownView Language
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InputFieldWithErrorView Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InputFieldWithLimitCounterView NameLimit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView NextPage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView PrevPage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32, Int32> SelectedPageIndicator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InputFieldWithErrorView Tag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InputFieldWithLimitCounterView TagLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public ClanSettingsDialogView() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_ButtonText() { }

	[CompilerGenerated]
	public CompositeButtonView get_Close() { }

	[CompilerGenerated]
	public CompositeButtonView get_CreateAndEdit() { }

	[CompilerGenerated]
	public ColorStyleViewDescription get_CreateCountStyle() { }

	[CompilerGenerated]
	public InputFieldWithErrorView get_Description() { }

	[CompilerGenerated]
	public InputFieldWithLimitCounterView get_DescriptionLimit() { }

	[CompilerGenerated]
	public ClanEmblemView get_Emblem() { }

	[CompilerGenerated]
	public Transform get_EmblemsContent() { }

	[CompilerGenerated]
	public int get_EmblemsPerPage() { }

	[CompilerGenerated]
	public DropdownView get_InviteType() { }

	[CompilerGenerated]
	public DropdownView get_Language() { }

	[CompilerGenerated]
	public InputFieldWithErrorView get_Name() { }

	[CompilerGenerated]
	public InputFieldWithLimitCounterView get_NameLimit() { }

	[CompilerGenerated]
	public CompositeButtonView get_NextPage() { }

	[CompilerGenerated]
	public CompositeButtonView get_PrevPage() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_SelectedPageIndicator() { }

	[CompilerGenerated]
	public InputFieldWithErrorView get_Tag() { }

	[CompilerGenerated]
	public InputFieldWithLimitCounterView get_TagLimit() { }

	[CompilerGenerated]
	private void set_ButtonText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_Close(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_CreateAndEdit(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_CreateCountStyle(ColorStyleViewDescription value) { }

	[CompilerGenerated]
	private void set_Description(InputFieldWithErrorView value) { }

	[CompilerGenerated]
	private void set_DescriptionLimit(InputFieldWithLimitCounterView value) { }

	[CompilerGenerated]
	private void set_Emblem(ClanEmblemView value) { }

	[CompilerGenerated]
	private void set_EmblemsContent(Transform value) { }

	[CompilerGenerated]
	private void set_EmblemsPerPage(int value) { }

	[CompilerGenerated]
	private void set_InviteType(DropdownView value) { }

	[CompilerGenerated]
	private void set_Language(DropdownView value) { }

	[CompilerGenerated]
	private void set_Name(InputFieldWithErrorView value) { }

	[CompilerGenerated]
	private void set_NameLimit(InputFieldWithLimitCounterView value) { }

	[CompilerGenerated]
	private void set_NextPage(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_PrevPage(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_SelectedPageIndicator(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_Tag(InputFieldWithErrorView value) { }

	[CompilerGenerated]
	private void set_TagLimit(InputFieldWithLimitCounterView value) { }

	public void SetIsCreating(bool value) { }

	public void SetState(State state) { }

}

