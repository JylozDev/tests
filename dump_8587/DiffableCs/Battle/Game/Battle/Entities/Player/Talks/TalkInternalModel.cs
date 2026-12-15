namespace Game.Battle.Entities.Player.Talks;

internal class TalkInternalModel
{
	private readonly Stack<RuntimeNode> _stack; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<RuntimeNode> <Added>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private NpcContextNode <Npc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<RuntimeNode> <Variants>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <HasCloseIntention>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <Updated>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private int <Select>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private NpcPhrase <NpcPhrase>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private PrintPhraseState <PrintState>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <Symbols>k__BackingField; //Field offset: 0x44

	public HashSet<RuntimeNode> Added
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasCloseIntention
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public NpcContextNode Npc
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private NpcPhrase NpcPhrase
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PrintPhraseState PrintState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Select
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Symbols
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool Updated
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public List<RuntimeNode> Variants
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TalkInternalModel() { }

	[CompilerGenerated]
	public HashSet<RuntimeNode> get_Added() { }

	[CompilerGenerated]
	public bool get_HasCloseIntention() { }

	[CompilerGenerated]
	public NpcContextNode get_Npc() { }

	[CompilerGenerated]
	public NpcPhrase get_NpcPhrase() { }

	[CompilerGenerated]
	public PrintPhraseState get_PrintState() { }

	[CompilerGenerated]
	public int get_Select() { }

	[CompilerGenerated]
	public int get_Symbols() { }

	[CompilerGenerated]
	public bool get_Updated() { }

	[CompilerGenerated]
	public List<RuntimeNode> get_Variants() { }

	public void MoveTo(RuntimeNode node) { }

	public void MoveToBack() { }

	[CompilerGenerated]
	public void set_HasCloseIntention(bool value) { }

	[CompilerGenerated]
	public void set_Npc(NpcContextNode value) { }

	[CompilerGenerated]
	private void set_NpcPhrase(NpcPhrase value) { }

	[CompilerGenerated]
	public void set_PrintState(PrintPhraseState value) { }

	[CompilerGenerated]
	public void set_Select(int value) { }

	[CompilerGenerated]
	public void set_Symbols(int value) { }

	[CompilerGenerated]
	public void set_Updated(bool value) { }

	public void SetPhrase(NpcPhrase phrase) { }

}

