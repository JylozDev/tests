namespace Models.Models.InventoryModel;

public class VehicleInventoryModel : InventoryModel
{
	private readonly int _startLinesCount; //Field offset: 0x20
	private readonly IPrimitiveModel<Int32> _additionalLinesModel; //Field offset: 0x28

	public virtual int LinesCount
	{
		 get { } //Length: 85
	}

	public VehicleInventoryModel(InventoryData data, int startLinesCount, IPrimitiveModel<Int32> additionalLinesModel) { }

	public virtual int get_LinesCount() { }

}

