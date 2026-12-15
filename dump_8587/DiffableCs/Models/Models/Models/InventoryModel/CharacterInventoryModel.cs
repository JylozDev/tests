namespace Models.Models.InventoryModel;

public class CharacterInventoryModel : InventoryModel
{
	private readonly IEquipSlotModel _backpackSlotModel; //Field offset: 0x20
	private readonly int _startLinesCount; //Field offset: 0x28

	private int AdditionalLinesCount
	{
		private get { } //Length: 179
	}

	public virtual int LinesCount
	{
		 get { } //Length: 189
	}

	public CharacterInventoryModel(InventoryData data, IEquipSlotModel backpackSlotModel, int startLinesCount) { }

	private int get_AdditionalLinesCount() { }

	public virtual int get_LinesCount() { }

}

