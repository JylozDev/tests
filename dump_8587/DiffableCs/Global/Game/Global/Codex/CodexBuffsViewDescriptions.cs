namespace Game.Global.Codex;

public class CodexBuffsViewDescriptions : ViewDescriptions<CodexBuffsDescription, CodexBuffsViewDescription>
{
	internal class CodexBuffsViewDescription : IIdentified
	{
		[CompilerGenerated]
		[SerializeField]
		private IdentifiedProperty<CodexBuffsDescription> <Identified>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private Sprite <Icon>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private Text <Header>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[SerializeField]
		private Text<String> <Description>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		[SerializeField]
		private CodexTip[] <Tips>k__BackingField; //Field offset: 0x30

		public private Text<String> Description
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

		public private Sprite Icon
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

		public private IdentifiedProperty<CodexBuffsDescription> Identified
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private CodexTip[] Tips
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public CodexBuffsViewDescription() { }

		[CompilerGenerated]
		public Text<String> get_Description() { }

		[CompilerGenerated]
		public Text get_Header() { }

		[CompilerGenerated]
		public Sprite get_Icon() { }

		public override string get_Id() { }

		[CompilerGenerated]
		public IdentifiedProperty<CodexBuffsDescription> get_Identified() { }

		[CompilerGenerated]
		public CodexTip[] get_Tips() { }

		[CompilerGenerated]
		private void set_Description(Text<String> value) { }

		[CompilerGenerated]
		private void set_Header(Text value) { }

		[CompilerGenerated]
		private void set_Icon(Sprite value) { }

		[CompilerGenerated]
		private void set_Identified(IdentifiedProperty<CodexBuffsDescription> value) { }

		[CompilerGenerated]
		private void set_Tips(CodexTip[] value) { }

	}


	public CodexBuffsViewDescriptions() { }

}

