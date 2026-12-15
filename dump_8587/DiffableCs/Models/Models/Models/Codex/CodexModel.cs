namespace Models.Models.Codex;

[DefaultMember("Item")]
public class CodexModel
{
	private readonly ReferenceMapData<CodexDescription, CodexEntryData> _codexData; //Field offset: 0x10

	public CodexEntryData Item
	{
		 get { } //Length: 83
	}

	public CodexModel(ReferenceMapData<CodexDescription, CodexEntryData> codexData) { }

	public CodexEntryData get_Item(CodexDescription page) { }

	public void Reset() { }

	public bool TrySetEntryFinished(CodexDescription page) { }

	public bool TrySetEntryStarted(CodexDescription page) { }

}

