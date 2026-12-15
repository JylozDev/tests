namespace System.Transactions;

public interface IPromotableSinglePhaseNotification
{

	public void Rollback(SinglePhaseEnlistment singlePhaseEnlistment) { }

}

