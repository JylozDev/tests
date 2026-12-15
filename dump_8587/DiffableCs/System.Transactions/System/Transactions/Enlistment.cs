namespace System.Transactions;

public class Enlistment
{
	internal bool done; //Field offset: 0x10

	internal Enlistment() { }

	public void Done() { }

	internal override void InternalOnDone() { }

}

