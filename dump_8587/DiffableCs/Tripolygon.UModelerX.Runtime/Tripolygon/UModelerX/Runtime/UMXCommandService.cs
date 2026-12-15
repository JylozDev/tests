namespace Tripolygon.UModelerX.Runtime;

public static class UMXCommandService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass76_0
	{
		public List<ValueTuple`2<UMXCommandObject, String>> commandObjects; //Field offset: 0x10
		public GameObject activeObject; //Field offset: 0x18
		public bool isUndo; //Field offset: 0x20
		public bool isRedo; //Field offset: 0x21

		public <>c__DisplayClass76_0() { }

		internal void <Sync>b__2() { }

		internal void <Sync>g__ExecuteRedo|1() { }

		internal void <Sync>g__ExecuteUndo|0() { }

	}

	internal class ExecutionScope : IDisposable
	{

		public ExecutionScope() { }

		public override void Dispose() { }

	}

	private static int counter; //Field offset: 0x0
	private static readonly Dictionary<String, UMXCommandObject> CommandObjectByName; //Field offset: 0x8
	private static readonly UMXCommandCollection CommandList; //Field offset: 0x10
	private static UMXCommandTransaction transaction; //Field offset: 0x18
	private static UMXCommandObject transactionObject; //Field offset: 0x20
	private static String[] oldUndoItems; //Field offset: 0x28
	private static String[] oldRedoItems; //Field offset: 0x30
	public static Action<String> commandExceptions; //Field offset: 0x38
	[CompilerGenerated]
	private static EventHandler<UMXCommandEventArgs> Undone; //Field offset: 0x40
	[CompilerGenerated]
	private static EventHandler<UMXCommandExecutedEventArgs> Executed; //Field offset: 0x48
	[CompilerGenerated]
	private static EventHandler<UMXCommandEventArgs> TransactionBegun; //Field offset: 0x50
	[CompilerGenerated]
	private static EventHandler<UMXCommandEventArgs> TransactionEnded; //Field offset: 0x58
	[CompilerGenerated]
	private static EventHandler<UMXCommandEventArgs> TransactionCancelled; //Field offset: 0x60
	[CompilerGenerated]
	private static EventHandler<UMXCommandInitializedEventArgs> Initialized; //Field offset: 0x68
	[CompilerGenerated]
	private static EventHandler<UMXCommandReleasedEventArgs> Released; //Field offset: 0x70
	[CompilerGenerated]
	private static bool <IsUndoing>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private static bool <IsRedoing>k__BackingField; //Field offset: 0x79
	[CompilerGenerated]
	private static bool <IsExecuting>k__BackingField; //Field offset: 0x7A
	[CompilerGenerated]
	private static bool <IsInitialized>k__BackingField; //Field offset: 0x7B
	[CompilerGenerated]
	private static Application <Application>k__BackingField; //Field offset: 0x80

	public static event EventHandler<UMXCommandExecutedEventArgs> Executed
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event EventHandler<UMXCommandInitializedEventArgs> Initialized
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event EventHandler<UMXCommandReleasedEventArgs> Released
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event EventHandler<UMXCommandEventArgs> TransactionBegun
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event EventHandler<UMXCommandEventArgs> TransactionCancelled
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event EventHandler<UMXCommandEventArgs> TransactionEnded
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event EventHandler<UMXCommandEventArgs> Undone
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static Application Application
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		internal set { } //Length: 113
	}

	public static UMXCommandCollection Commands
	{
		 get { } //Length: 79
	}

	public private static bool IsExecuting
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public private static bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public private static bool IsRedoing
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public static bool IsTransactional
	{
		 get { } //Length: 83
	}

	public internal static bool IsUndoing
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		internal set { } //Length: 84
	}

	public static String[] OldRedoItems
	{
		 get { } //Length: 79
	}

	public static String[] OldUndoItems
	{
		 get { } //Length: 79
	}

	private static UMXCommandService() { }

	[CompilerGenerated]
	public static void add_Executed(EventHandler<UMXCommandExecutedEventArgs> value) { }

	[CompilerGenerated]
	public static void add_Initialized(EventHandler<UMXCommandInitializedEventArgs> value) { }

	[CompilerGenerated]
	public static void add_Released(EventHandler<UMXCommandReleasedEventArgs> value) { }

	[CompilerGenerated]
	public static void add_TransactionBegun(EventHandler<UMXCommandEventArgs> value) { }

	[CompilerGenerated]
	public static void add_TransactionCancelled(EventHandler<UMXCommandEventArgs> value) { }

	[CompilerGenerated]
	public static void add_TransactionEnded(EventHandler<UMXCommandEventArgs> value) { }

	[CompilerGenerated]
	public static void add_Undone(EventHandler<UMXCommandEventArgs> value) { }

	public static ICommandTransaction BeginTransaction(string transactionName) { }

	internal static void ClearObject(UMXCommandObject commandObject) { }

	internal static void CommitTransaction(UMXCommandTransaction transaction) { }

	private static object CreateCommandItem(int index, string item) { }

	private static UMXCommandObject CreateCommandObject(ICommand command) { }

	private static void DisposeCommandItem(object obj) { }

	public static void Execute(ICommand command) { }

	internal static List<UMXCommandObject> FindCommands(Predicate<ICommand> predicate) { }

	[CompilerGenerated]
	internal static Application get_Application() { }

	public static UMXCommandCollection get_Commands() { }

	[CompilerGenerated]
	public static bool get_IsExecuting() { }

	[CompilerGenerated]
	public static bool get_IsInitialized() { }

	[CompilerGenerated]
	public static bool get_IsRedoing() { }

	public static bool get_IsTransactional() { }

	[CompilerGenerated]
	public static bool get_IsUndoing() { }

	public static String[] get_OldRedoItems() { }

	public static String[] get_OldUndoItems() { }

	public static ICommand GetCommand(object obj) { }

	private static GameObject GetCommandActiveObject(UMXCommandObject commandObject) { }

	private static GameObject GetGruopCommandActiveObject(UMXCommandGroup commandGroups) { }

	public static object GetObject(ICommand command) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Initialize(Application application, String[] undoItems, String[] redoItems) { }

	internal static void InvokeExecutedEvent(object commandObject, string commandName, bool isRedoing) { }

	internal static void InvokeUndoneEvent(object commandObject, string commandName) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Release(bool backup) { }

	[CompilerGenerated]
	public static void remove_Executed(EventHandler<UMXCommandExecutedEventArgs> value) { }

	[CompilerGenerated]
	public static void remove_Initialized(EventHandler<UMXCommandInitializedEventArgs> value) { }

	[CompilerGenerated]
	public static void remove_Released(EventHandler<UMXCommandReleasedEventArgs> value) { }

	[CompilerGenerated]
	public static void remove_TransactionBegun(EventHandler<UMXCommandEventArgs> value) { }

	[CompilerGenerated]
	public static void remove_TransactionCancelled(EventHandler<UMXCommandEventArgs> value) { }

	[CompilerGenerated]
	public static void remove_TransactionEnded(EventHandler<UMXCommandEventArgs> value) { }

	[CompilerGenerated]
	public static void remove_Undone(EventHandler<UMXCommandEventArgs> value) { }

	internal static void RollbackTransaction(UMXCommandTransaction transaction) { }

	[CompilerGenerated]
	internal static void set_Application(Application value) { }

	[CompilerGenerated]
	private static void set_IsExecuting(bool value) { }

	[CompilerGenerated]
	private static void set_IsInitialized(bool value) { }

	[CompilerGenerated]
	private static void set_IsRedoing(bool value) { }

	[CompilerGenerated]
	internal static void set_IsUndoing(bool value) { }

	private static void Sync() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Update() { }

	internal static void UpdateCommand(String[] undoItems, String[] redoItems) { }

}

