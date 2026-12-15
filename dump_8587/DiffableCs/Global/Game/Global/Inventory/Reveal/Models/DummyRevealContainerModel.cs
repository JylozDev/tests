namespace Game.Global.Inventory.Reveal.Models;

[DefaultMember("Item")]
public class DummyRevealContainerModel : IRevealContainerModel
{
	private static readonly Dictionary<Int32, String> Empty; //Field offset: 0x0

	public override string Item
	{
		 get { } //Length: 18
		 set { } //Length: 3
	}

	public override int RevealingCount
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public override int Slot
	{
		 get { } //Length: 3
	}

	private static DummyRevealContainerModel() { }

	public DummyRevealContainerModel() { }

	public override void Clear() { }

	public override bool ContainsKey(int key) { }

	public override string get_Item(int key) { }

	public override int get_RevealingCount() { }

	public override int get_Slot() { }

	public override Enumerator<Int32, String> GetEnumerator() { }

	public override void IncrementSlot() { }

	public override bool Remove(int key) { }

	public override void set_Item(int key, string value) { }

	public override void set_RevealingCount(int value) { }

}

