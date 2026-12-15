namespace Game.Global.Codex.Views;

public class CodexDialogView : MonoBehaviour
{
	internal enum CodexTabs : int
	{
		Hints = 0,
		Buffs = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <LabelScroll>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <LabelContainer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ContainerView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GameObject <EmptyContainerView>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private LocalizeStringEvent _mainHeader; //Field offset: 0x40
	[SerializeField]
	private LocalizeStringEvent _mainDescription; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private GameObject <DescriptionContainer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private List<TabView`1<CodexTabs>> <Tabs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private CodexPageView <PageView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <CloseButton>k__BackingField; //Field offset: 0x68

	public private ClickButtonView CloseButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject ContainerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject DescriptionContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject EmptyContainerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform LabelContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrollRect LabelScroll
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CodexPageView PageView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<TabView`1<CodexTabs>> Tabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CodexDialogView() { }

	[CompilerGenerated]
	public ClickButtonView get_CloseButton() { }

	[CompilerGenerated]
	public GameObject get_ContainerView() { }

	[CompilerGenerated]
	public GameObject get_DescriptionContainer() { }

	[CompilerGenerated]
	public GameObject get_EmptyContainerView() { }

	[CompilerGenerated]
	public RectTransform get_LabelContainer() { }

	[CompilerGenerated]
	public ScrollRect get_LabelScroll() { }

	[CompilerGenerated]
	public CodexPageView get_PageView() { }

	[CompilerGenerated]
	public List<TabView`1<CodexTabs>> get_Tabs() { }

	[CompilerGenerated]
	private void set_CloseButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_ContainerView(GameObject value) { }

	[CompilerGenerated]
	private void set_DescriptionContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_EmptyContainerView(GameObject value) { }

	[CompilerGenerated]
	private void set_LabelContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_LabelScroll(ScrollRect value) { }

	[CompilerGenerated]
	private void set_PageView(CodexPageView value) { }

	[CompilerGenerated]
	private void set_Tabs(List<TabView`1<CodexTabs>> value) { }

	public void SetHeaderAndDescription(IText header, IText description) { }

}

