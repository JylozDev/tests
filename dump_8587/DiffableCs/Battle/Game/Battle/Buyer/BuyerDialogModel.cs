namespace Game.Battle.Buyer;

public class BuyerDialogModel
{
	[CompilerGenerated]
	private readonly InputModel <TotalWorkbenchInfoInputModel>k__BackingField; //Field offset: 0x10
	private int _lastInventoryChangedUpdate; //Field offset: 0x18

	public InputModel TotalWorkbenchInfoInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool WasInventoryChangedThisFrame
	{
		 get { } //Length: 27
	}

	public BuyerDialogModel() { }

	[CompilerGenerated]
	public InputModel get_TotalWorkbenchInfoInputModel() { }

	public bool get_WasInventoryChangedThisFrame() { }

	public void MarkInventoryChanged() { }

}

