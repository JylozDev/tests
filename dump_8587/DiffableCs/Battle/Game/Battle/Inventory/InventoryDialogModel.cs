namespace Game.Battle.Inventory;

public class InventoryDialogModel : ScreenModel
{
	[CompilerGenerated]
	private CurrentInventoryModel <CurrentInventoryModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <NeedReopenInventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <NeedSoundOnClose>k__BackingField; //Field offset: 0x21
	public InputModel TotalMoneyInfoInputModel; //Field offset: 0x28

	public private CurrentInventoryModel CurrentInventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool NeedReopenInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool NeedSoundOnClose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public InventoryDialogModel() { }

	[CompilerGenerated]
	public CurrentInventoryModel get_CurrentInventoryModel() { }

	[CompilerGenerated]
	public bool get_NeedReopenInventory() { }

	[CompilerGenerated]
	public bool get_NeedSoundOnClose() { }

	public void Open(CurrentInventoryModel inventoryModel) { }

	[CompilerGenerated]
	private void set_CurrentInventoryModel(CurrentInventoryModel value) { }

	[CompilerGenerated]
	public void set_NeedReopenInventory(bool value) { }

	[CompilerGenerated]
	public void set_NeedSoundOnClose(bool value) { }

}

