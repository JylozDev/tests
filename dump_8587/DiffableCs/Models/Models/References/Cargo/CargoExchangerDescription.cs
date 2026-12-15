namespace Models.References.Cargo;

[BinarySerializable]
public class CargoExchangerDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsSettlementLocked>k__BackingField; //Field offset: 0x20

	public bool IsSettlementLocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangerDescription(string id, int index, bool isSettlementLocked) { }

	[CompilerGenerated]
	public bool get_IsSettlementLocked() { }

}

