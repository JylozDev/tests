namespace System.Transactions;

public class Transaction : IDisposable, ISerializable
{
	[ThreadStatic]
	private static Transaction ambient; //Field offset: 0x80000000
	private IsolationLevel level; //Field offset: 0x10
	private TransactionInformation info; //Field offset: 0x18
	private ArrayList dependents; //Field offset: 0x20
	private List<IEnlistmentNotification> volatiles; //Field offset: 0x28
	private List<ISinglePhaseNotification> durables; //Field offset: 0x30
	private IPromotableSinglePhaseNotification pspe; //Field offset: 0x38
	private bool aborted; //Field offset: 0x40
	private TransactionScope scope; //Field offset: 0x48
	private Exception innerException; //Field offset: 0x50
	[CompilerGenerated]
	private TransactionCompletedEventHandler TransactionCompletedInternal; //Field offset: 0x58

	private bool Aborted
	{
		private set { } //Length: 37
	}

	public static Transaction Current
	{
		 get { } //Length: 59
	}

	internal static Transaction CurrentInternal
	{
		internal get { } //Length: 52
	}

	internal List<ISinglePhaseNotification> Durables
	{
		internal get { } //Length: 122
	}

	internal TransactionScope Scope
	{
		internal get { } //Length: 5
	}

	public TransactionInformation TransactionInformation
	{
		 get { } //Length: 26
	}

	internal List<IEnlistmentNotification> Volatiles
	{
		internal get { } //Length: 122
	}

	internal Transaction() { }

	public override void Dispose() { }

	[MonoTODO("EnlistmentOptions being ignored")]
	public Enlistment EnlistVolatile(IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions) { }

	private Enlistment EnlistVolatileInternal(IEnlistmentNotification notification, EnlistmentOptions options) { }

	private static void EnsureIncompleteCurrentScope() { }

	public virtual bool Equals(object obj) { }

	private bool Equals(Transaction t) { }

	private void FireCompleted() { }

	public static Transaction get_Current() { }

	internal static Transaction get_CurrentInternal() { }

	internal List<ISinglePhaseNotification> get_Durables() { }

	internal TransactionScope get_Scope() { }

	public TransactionInformation get_TransactionInformation() { }

	internal List<IEnlistmentNotification> get_Volatiles() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Transaction x, Transaction y) { }

	public static bool op_Inequality(Transaction x, Transaction y) { }

	public void Rollback() { }

	public void Rollback(Exception e) { }

	internal void Rollback(Exception ex, object abortingEnlisted) { }

	private void set_Aborted(bool value) { }

	[MonoTODO]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

