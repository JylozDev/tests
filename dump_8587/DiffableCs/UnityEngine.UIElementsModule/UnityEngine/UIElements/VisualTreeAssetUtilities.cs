namespace UnityEngine.UIElements;

[Extension]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal static class VisualTreeAssetUtilities
{
	[CompilerGenerated]
	private sealed class <EnumerateEnclosingNamespaces>d__0 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string fullTypeName; //Field offset: 0x28
		public string <>3__fullTypeName; //Field offset: 0x30
		private int <startIndex>5__1; //Field offset: 0x38
		private int <lastDot>5__2; //Field offset: 0x3C

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public <EnumerateEnclosingNamespaces>d__0(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[IteratorStateMachine(typeof(<EnumerateEnclosingNamespaces>d__0))]
	public static IEnumerable<String> EnumerateEnclosingNamespaces(string fullTypeName) { }

	[Extension]
	public static UxmlNamespaceDefinition FindUxmlNamespaceDefinitionForTypeName(VisualTreeAsset vta, UxmlAsset asset, string fullTypeName) { }

}

