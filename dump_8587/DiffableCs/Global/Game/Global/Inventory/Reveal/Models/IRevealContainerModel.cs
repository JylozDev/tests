namespace Game.Global.Inventory.Reveal.Models;

[DefaultMember("Item")]
public interface IRevealContainerModel
{

	public string Item
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int RevealingCount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int Slot
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public bool ContainsKey(int key) { }

	public string get_Item(int key) { }

	public int get_RevealingCount() { }

	public int get_Slot() { }

	public Enumerator<Int32, String> GetEnumerator() { }

	public void IncrementSlot() { }

	public bool Remove(int key) { }

	public void set_Item(int key, string value) { }

	public void set_RevealingCount(int value) { }

}

