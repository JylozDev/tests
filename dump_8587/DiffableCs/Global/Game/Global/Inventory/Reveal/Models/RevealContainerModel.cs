namespace Game.Global.Inventory.Reveal.Models;

[DefaultMember("Item")]
public class RevealContainerModel : IRevealContainerModel
{
	private readonly Dictionary<Int32, String> _snapshot; //Field offset: 0x10
	[CompilerGenerated]
	private int <Slot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <RevealingCount>k__BackingField; //Field offset: 0x1C

	public override string Item
	{
		 get { } //Length: 81
		 set { } //Length: 97
	}

	public override int RevealingCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private override int Slot
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal RevealContainerModel(Dictionary<Int32, String> snapshot) { }

	public override void Clear() { }

	public override bool ContainsKey(int key) { }

	public override string get_Item(int key) { }

	[CompilerGenerated]
	public override int get_RevealingCount() { }

	[CompilerGenerated]
	public override int get_Slot() { }

	public override Enumerator<Int32, String> GetEnumerator() { }

	public override void IncrementSlot() { }

	public override bool Remove(int key) { }

	public override void set_Item(int key, string value) { }

	[CompilerGenerated]
	public override void set_RevealingCount(int value) { }

	[CompilerGenerated]
	private void set_Slot(int value) { }

}

