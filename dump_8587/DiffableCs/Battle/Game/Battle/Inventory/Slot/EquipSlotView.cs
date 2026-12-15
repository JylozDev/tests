namespace Game.Battle.Inventory.Slot;

public class EquipSlotView : MonoBehaviour, ISlotIconView
{
	[SerializeField]
	private ImageExtend _emptyIcon; //Field offset: 0x20
	[SerializeField]
	private Image _emptyBack; //Field offset: 0x28
	[SerializeField]
	private ImageExtend _lockIcon; //Field offset: 0x30
	private Nullable<Boolean> _emptyIconEnabled; //Field offset: 0x38
	private Nullable<Boolean> _emptyBackEnabled; //Field offset: 0x3A
	private Nullable<Boolean> _lockIconEnabled; //Field offset: 0x3C

	public EquipSlotView() { }

	public override void SetEmpty() { }

	public override void SetIcon() { }

	public override void SetLock() { }

	private void UpdateEnabled(bool emptyIconEnabled, bool emptyBackEnabled, bool lockIconEnabled) { }

}

