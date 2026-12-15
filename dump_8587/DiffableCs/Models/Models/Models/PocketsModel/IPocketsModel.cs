namespace Models.Models.PocketsModel;

public interface IPocketsModel
{

	public int Count
	{
		 get { } //Length: 0
	}

	public IPocketSlotsModel Slots
	{
		 get { } //Length: 0
	}

	public int StartPocketsCount
	{
		 get { } //Length: 0
	}

	public int get_Count() { }

	public IPocketSlotsModel get_Slots() { }

	public int get_StartPocketsCount() { }

	public bool TryGetSlot(PocketSlotDescription slot, out IPocketSlotModel model) { }

}

