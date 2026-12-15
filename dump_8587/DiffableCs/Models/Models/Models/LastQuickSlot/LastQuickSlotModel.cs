namespace Models.Models.LastQuickSlot;

public class LastQuickSlotModel
{
	private readonly IPrimitiveData<QuickSlotDescription> _slot; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isEmptyHands; //Field offset: 0x18

	public bool IsEmptyHands
	{
		 get { } //Length: 70
	}

	public bool IsSet
	{
		 get { } //Length: 235
	}

	public QuickSlotDescription Slot
	{
		 get { } //Length: 181
	}

	public LastQuickSlotModel(IPrimitiveData<QuickSlotDescription> slot, IPrimitiveData<Boolean> isEmptyHands) { }

	public bool get_IsEmptyHands() { }

	public bool get_IsSet() { }

	public QuickSlotDescription get_Slot() { }

	public void Set(QuickSlotDescription slot, bool isEmptyHands) { }

	public void Unset() { }

}

