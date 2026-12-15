namespace Game.Battle.Inventory.Slot;

public class SlotLockedView : MonoBehaviour
{
	internal enum LockType : int
	{
		None = 0,
		Default = 1,
		VendorTree = 2,
	}

	[SerializeField]
	private GameObject _blackout; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<LockType> <LockTypeState>k__BackingField; //Field offset: 0x28

	public private EnumStateElement<LockType> LockTypeState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SlotLockedView() { }

	[CompilerGenerated]
	public EnumStateElement<LockType> get_LockTypeState() { }

	[CompilerGenerated]
	private void set_LockTypeState(EnumStateElement<LockType> value) { }

	public void SetLocked(bool hasBlackout, LockType lockType) { }

}

