namespace System.Transactions;

public sealed class TransactionCompletedEventHandler : MulticastDelegate
{

	public TransactionCompletedEventHandler(object object, IntPtr method) { }

	public override void Invoke(object sender, TransactionEventArgs e) { }

}

