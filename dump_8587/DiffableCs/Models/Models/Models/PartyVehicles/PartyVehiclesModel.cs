namespace Models.Models.PartyVehicles;

public class PartyVehiclesModel
{
	[CompilerGenerated]
	private sealed class <GetAllVehicles>d__6 : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		public PartyVehiclesModel <>4__this; //Field offset: 0x20
		private Enumerator<Int64, PartyVehicleData> <>7__wrap1; //Field offset: 0x28

		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 33
		}

		[DebuggerHidden]
		public <GetAllVehicles>d__6(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Int32> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[DebuggerHidden]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly DictionaryData<Int64, PartyVehicleData> _data; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 68
	}

	public PartyVehiclesModel(DictionaryData<Int64, PartyVehicleData> data) { }

	public PartyVehicleModel Add(long publicId, int entityId, VehicleTypeDescription type) { }

	public int get_Count() { }

	public KeyCollection<Int64, PartyVehicleData> GetAllVehicleOwnerPublicIds() { }

	[IteratorStateMachine(typeof(<GetAllVehicles>d__6))]
	public IEnumerable<Int32> GetAllVehicles() { }

	public void Remove(long publicId) { }

}

