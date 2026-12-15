namespace TalkSystem.TalkSystem.Runtime.Contexts;

public class NpcContextNode : RuntimeNode
{
	[CompilerGenerated]
	[SerializeField]
	private NpcPhrase[] <Phrases>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <ManualSkipTalk>k__BackingField; //Field offset: 0x28

	public private bool ManualSkipTalk
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private NpcPhrase[] Phrases
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NpcContextNode(bool manualSkipTalk, NpcPhrase[] phrases) { }

	[CompilerGenerated]
	public bool get_ManualSkipTalk() { }

	[CompilerGenerated]
	public NpcPhrase[] get_Phrases() { }

	[CompilerGenerated]
	private void set_ManualSkipTalk(bool value) { }

	[CompilerGenerated]
	private void set_Phrases(NpcPhrase[] value) { }

}

