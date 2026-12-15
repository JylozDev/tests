namespace Models.Models.InventorySlot;

[IsReadOnly]
[Nullable(0)]
[NullableContext(2)]
public struct InventorySlot : IEquatable<InventorySlot>
{
	private static readonly int DurabilityBits; //Field offset: 0x0
	private static readonly int PayloadBits; //Field offset: 0x4
	private static readonly int ItemBits; //Field offset: 0x8
	private static readonly int DurabilityShift; //Field offset: 0xC
	private static readonly int PayloadShift; //Field offset: 0x10
	private static readonly int ItemShift; //Field offset: 0x14
	private static readonly int DurabilityMask; //Field offset: 0x18
	private static readonly int PayloadMask; //Field offset: 0x1C
	private static readonly int ItemMask; //Field offset: 0x20
	private static readonly int ExceptDurabilityMask; //Field offset: 0x24
	private static readonly int ExceptPayloadMask; //Field offset: 0x28
	private static readonly int ExceptItemMask; //Field offset: 0x2C
	private readonly int _raw; //Field offset: 0x0

	public int Durability
	{
		 get { } //Length: 100
	}

	public InventoryItemDescription Item
	{
		 get { } //Length: 194
	}

	public int Payload
	{
		 get { } //Length: 100
	}

	public int Raw
	{
		 get { } //Length: 3
	}

	private static InventorySlot() { }

	public InventorySlot(InventoryItemDescription item, int payload, int durability) { }

	private InventorySlot(int raw) { }

	public override bool Equals(InventorySlot other) { }

	public virtual bool Equals(object obj) { }

	public static InventorySlot FromRaw(int raw) { }

	public int get_Durability() { }

	public InventoryItemDescription get_Item() { }

	public int get_Payload() { }

	public int get_Raw() { }

	public virtual int GetHashCode() { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[Conditional("DEVELOP")]
	private static void ValidateDurability(int durability) { }

	[Conditional("DEVELOP")]
	private static void ValidatePayload(int payload) { }

	public InventorySlot WithDurability(int durability) { }

	public InventorySlot WithItem(InventoryItemDescription item) { }

	public InventorySlot WithPayload(int payload) { }

}

