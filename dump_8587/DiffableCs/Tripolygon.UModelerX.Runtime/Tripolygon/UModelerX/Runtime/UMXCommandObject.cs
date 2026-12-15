namespace Tripolygon.UModelerX.Runtime;

internal sealed class UMXCommandObject : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FieldInfo, Boolean> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Copy>b__14_0(FieldInfo item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ICommand command; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <GetObject>b__0(KeyValuePair<ICommand, UMXCommandObject> a) { }

	}

	private static readonly Dictionary<ICommand, UMXCommandObject> CommandObjectByCommand; //Field offset: 0x0
	private ICommand originalCommand; //Field offset: 0x18
	[SerializeReference]
	private ICommand command; //Field offset: 0x20

	public ICommand Command
	{
		 get { } //Length: 5
		 set { } //Length: 271
	}

	private static UMXCommandObject() { }

	public UMXCommandObject() { }

	public static void Clear() { }

	private static void Copy(ICommand sourceCommand, ICommand destCommand) { }

	public ICommand get_Command() { }

	public static UMXCommandObject GetObject(ICommand command) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Redo() { }

	private void RefreshCommand() { }

	public void set_Command(ICommand value) { }

	public virtual string ToString() { }

	public void Undo() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

