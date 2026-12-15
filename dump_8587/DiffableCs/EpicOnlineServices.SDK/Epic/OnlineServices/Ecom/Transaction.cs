namespace Epic.OnlineServices.Ecom;

public sealed class Transaction : Handle
{

	public Transaction() { }

	public Transaction(IntPtr innerHandle) { }

	public Result CopyEntitlementByIndex(ref TransactionCopyEntitlementByIndexOptions options, out Nullable<Entitlement>& outEntitlement) { }

	public uint GetEntitlementsCount(ref TransactionGetEntitlementsCountOptions options) { }

	public Result GetTransactionId(out Utf8String outBuffer) { }

	public void Release() { }

}

