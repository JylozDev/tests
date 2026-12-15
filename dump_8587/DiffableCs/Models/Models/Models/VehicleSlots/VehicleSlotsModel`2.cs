namespace Models.Models.VehicleSlots;

public class VehicleSlotsModel : IEnumerable<VehicleSlotModel`2<TVehicleSlotDescription, TVehicle>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__7 : IEnumerator<VehicleSlotModel`2<TVehicleSlotDescription, TVehicle>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private VehicleSlotModel<TVehicleSlotDescription, TVehicle> <>2__current; //Field offset: 0x0
		public VehicleSlotsModel<TVehicleSlotDescription, TVehicle> <>4__this; //Field offset: 0x0
		private Enumerator<TVehicleSlotDescription, VehicleSlotModel<TVehicleSlotDescription, TVehicle>> <>7__wrap1; //Field offset: 0x0

		private override VehicleSlotModel<TVehicleSlotDescription, TVehicle> System.Collections.Generic.IEnumerator<Models.Models.VehicleSlot.VehicleSlotModel<TVehicleSlotDescription,TVehicle>>.Current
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
		public <GetEnumerator>d__7(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override VehicleSlotModel<TVehicleSlotDescription, TVehicle> System.Collections.Generic.IEnumerator<Models.Models.VehicleSlot.VehicleSlotModel<TVehicleSlotDescription,TVehicle>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly Dictionary<TVehicleSlotDescription, VehicleSlotModel`2<TVehicleSlotDescription, TVehicle>> _slots; //Field offset: 0x0

	public VehicleSlotsModel`2(IReferenceMapData<TVehicleSlotDescription, IPrimitiveData`1<TVehicle>> selectedVehiclesInSlots) { }

	public VehicleSlotModel<TVehicleSlotDescription, TVehicle> FindFirstEmptySlot() { }

	public TVehicleSlotDescription FindFirstEmptySlotDescription() { }

	public VehicleSlotModel<TVehicleSlotDescription, TVehicle> FindFirstNotEmptySlot() { }

	public TVehicleSlotDescription FindFirstNotEmptySlotDescription() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__7))]
	public override IEnumerator<VehicleSlotModel`2<TVehicleSlotDescription, TVehicle>> GetEnumerator() { }

	public VehicleSlotModel<TVehicleSlotDescription, TVehicle> GetSlotByDescription(TVehicleSlotDescription description) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

