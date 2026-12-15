namespace Game.Global.Codex;

public class CodexViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CodexDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Text <Header>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CodexTip[] <Tips>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <IsMandatory>k__BackingField; //Field offset: 0x30

	public private Text Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CodexDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsMandatory
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private CodexTip[] Tips
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CodexViewDescription() { }

	[CompilerGenerated]
	public Text get_Description() { }

	[CompilerGenerated]
	public Text get_Header() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CodexDescription> get_Identified() { }

	[CompilerGenerated]
	public bool get_IsMandatory() { }

	[CompilerGenerated]
	public CodexTip[] get_Tips() { }

	[CompilerGenerated]
	private void set_Description(Text value) { }

	[CompilerGenerated]
	private void set_Header(Text value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CodexDescription> value) { }

	[CompilerGenerated]
	private void set_IsMandatory(bool value) { }

	[CompilerGenerated]
	private void set_Tips(CodexTip[] value) { }

}

