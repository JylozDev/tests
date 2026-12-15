namespace Models.Models.CargoInventory;

[DefaultMember("Item")]
public abstract class CargoInventoryModel : IEnumerable<CargoInventorySlotModel>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__13 : IEnumerator<CargoInventorySlotModel>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private CargoInventorySlotModel <>2__current; //Field offset: 0x18
		public CargoInventoryModel <>4__this; //Field offset: 0x20
		private int <slotsCount>5__2; //Field offset: 0x28
		private Enumerator<CargoInventorySlotDescription, CargoInventorySlotModel> <>7__wrap2; //Field offset: 0x30

		private override CargoInventorySlotModel System.Collections.Generic.IEnumerator<Models.Models.CargoInventorySlot.CargoInventorySlotModel>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetEnumerator>d__13(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override CargoInventorySlotModel System.Collections.Generic.IEnumerator<Models.Models.CargoInventorySlot.CargoInventorySlotModel>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly Dictionary<CargoInventorySlotDescription, CargoInventorySlotModel> _slots; //Field offset: 0x10

	public CargoInventorySlotModel Item
	{
		 get { } //Length: 83
	}

	public CargoInventorySlotModel Item
	{
		 get { } //Length: 179
	}

	public abstract int MaxSlotsCount
	{
		 get { } //Length: 0
	}

	public abstract int SlotsCount
	{
		 get { } //Length: 0
	}

	protected CargoInventoryModel(CargoInventoryData data) { }

	public CargoInventorySlotModel get_Item(CargoInventorySlotDescription slotDescription) { }

	public CargoInventorySlotModel get_Item(int slotIndex) { }

	public abstract int get_MaxSlotsCount() { }

	public abstract int get_SlotsCount() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__13))]
	public override IEnumerator<CargoInventorySlotModel> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetEmptySlot(out CargoInventorySlotModel slot) { }

	public bool TryGetNotEmptySlot(out CargoInventorySlotModel slot) { }

	public bool TryGetSlot(CargoInventorySlotDescription slotDescription, out CargoInventorySlotModel slot) { }

}

