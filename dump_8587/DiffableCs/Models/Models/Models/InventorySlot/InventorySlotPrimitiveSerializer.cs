namespace Models.Models.InventorySlot;

[Nullable(0)]
[NullableContext(1)]
public class InventorySlotPrimitiveSerializer : IPrimitiveSerializer<InventorySlot>
{

	public InventorySlotPrimitiveSerializer() { }

	public override bool TryReadBinary(IBinaryReadStream stream, out InventorySlot value) { }

	public override bool TryReadValue(IValue rawValue, out InventorySlot value) { }

	public override void WriteBinary(InventorySlot value, IBinaryWriteStream stream) { }

	public override void WriteValue(InventorySlot value, IStream stream) { }

}

