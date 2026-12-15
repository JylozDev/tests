namespace System.Transactions;

public interface IEnlistmentNotification
{

	public void Rollback(Enlistment enlistment) { }

}

