namespace Game.Global.Codex;

public class CodexDialogModel : ScreenModel
{
	[CompilerGenerated]
	private CodexDescription <SelectedPage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CodexBuffsDescription <SelectedBuffPage>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TabData<CodexTabs> <CurrentTab>k__BackingField; //Field offset: 0x28

	public TabData<CodexTabs> CurrentTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CodexBuffsDescription SelectedBuffPage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CodexDescription SelectedPage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CodexDialogModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public TabData<CodexTabs> get_CurrentTab() { }

	[CompilerGenerated]
	public CodexBuffsDescription get_SelectedBuffPage() { }

	[CompilerGenerated]
	public CodexDescription get_SelectedPage() { }

	public void Open(CodexTabs tab) { }

	public void Open(CodexTabs tab, CodexBuffsDescription buffsDescription) { }

	[CompilerGenerated]
	public void set_SelectedBuffPage(CodexBuffsDescription value) { }

	[CompilerGenerated]
	public void set_SelectedPage(CodexDescription value) { }

}

