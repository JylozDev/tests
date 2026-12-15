namespace Models.Models.InventoryModel;

public class DynamicLinesCountInventoryModel : InventoryModel
{
	private readonly IPrimitiveData<Int32> _lineCount; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _takeOnlyLinesCount; //Field offset: 0x28

	public virtual int LinesCount
	{
		 get { } //Length: 70
	}

	public virtual int TakeOnlyLinesCount
	{
		 get { } //Length: 73
	}

	public DynamicLinesCountInventoryModel(InventoryData data, InventoryCellsSizeDescription inventoryCellsSizeDescription, IPrimitiveData<Int32> lineCount, IPrimitiveData<Int32> takeOnlyLinesCount = null) { }

	public virtual int get_LinesCount() { }

	public virtual int get_TakeOnlyLinesCount() { }

	public void SetLineCount(int lineCount) { }

	public void SetTakeOnlyLinesCount(int takeOnlyLinesCount) { }

}

