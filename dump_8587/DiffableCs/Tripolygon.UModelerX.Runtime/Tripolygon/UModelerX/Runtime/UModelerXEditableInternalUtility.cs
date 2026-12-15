namespace Tripolygon.UModelerX.Runtime;

internal static class UModelerXEditableInternalUtility
{
	[CompilerGenerated]
	private sealed class <GetChilds>d__0 : IEnumerable<Transform>, IEnumerable, IEnumerator<Transform>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Transform <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private Transform transform; //Field offset: 0x28
		public Transform <>3__transform; //Field offset: 0x30
		private GameObject[] <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40

		private override Transform System.Collections.Generic.IEnumerator<UnityEngine.Transform>.Current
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
		public <GetChilds>d__0(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Transform> System.Collections.Generic.IEnumerable<UnityEngine.Transform>.GetEnumerator() { }

		[DebuggerHidden]
		private override Transform System.Collections.Generic.IEnumerator<UnityEngine.Transform>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[IteratorStateMachine(typeof(<GetChilds>d__0))]
	public static IEnumerable<Transform> GetChilds(Transform transform) { }

}

