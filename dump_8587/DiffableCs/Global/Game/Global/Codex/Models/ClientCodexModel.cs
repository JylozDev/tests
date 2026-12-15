namespace Game.Global.Codex.Models;

[DefaultMember("Item")]
public class ClientCodexModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Codex", "Action", "ForceHide"})]
	private readonly Queue<ValueTuple`3<CodexDescription, Action, Boolean>> _queue; //Field offset: 0x10
	private readonly CodexModel _serverModel; //Field offset: 0x18
	[CompilerGenerated]
	private bool <HasActiveModal>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <UnlockedHintsCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private int <ViewedHintsCount>k__BackingField; //Field offset: 0x28

	public bool HasActiveModal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public CodexEntryData Item
	{
		 get { } //Length: 30
	}

	public int UnlockedHintsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ViewedHintsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ClientCodexModel(CodexModel serverModel) { }

	[CompilerGenerated]
	public bool get_HasActiveModal() { }

	public CodexEntryData get_Item(CodexDescription codex) { }

	[CompilerGenerated]
	public int get_UnlockedHintsCount() { }

	[CompilerGenerated]
	public int get_ViewedHintsCount() { }

	[CompilerGenerated]
	public void set_HasActiveModal(bool value) { }

	[CompilerGenerated]
	public void set_UnlockedHintsCount(int value) { }

	[CompilerGenerated]
	public void set_ViewedHintsCount(int value) { }

	public bool TryDequeueHint(out CodexDescription codex, out Action action, out bool forceHide) { }

	public bool TryEnqueueHint(CodexDescription codex, Action action = null, bool forceHide = false) { }

}

