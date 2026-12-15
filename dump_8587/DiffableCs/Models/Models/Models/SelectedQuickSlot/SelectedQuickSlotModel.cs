namespace Models.Models.SelectedQuickSlot;

public class SelectedQuickSlotModel
{
	private readonly IPrimitiveData<QuickSlotDescription> _selectedQuickSlot; //Field offset: 0x10
	[CompilerGenerated]
	private bool <ItemChanged>k__BackingField; //Field offset: 0x18

	public bool ItemChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public QuickSlotDescription Slot
	{
		 get { } //Length: 181
		 set { } //Length: 194
	}

	public SelectedQuickSlotModel(IPrimitiveData<QuickSlotDescription> selectedQuickSlot) { }

	[CompilerGenerated]
	public bool get_ItemChanged() { }

	public QuickSlotDescription get_Slot() { }

	[CompilerGenerated]
	public void set_ItemChanged(bool value) { }

	public void set_Slot(QuickSlotDescription value) { }

}

