namespace Epic.OnlineServices;

public sealed class EpicAccountId : Handle
{

	public EpicAccountId() { }

	public EpicAccountId(IntPtr innerHandle) { }

	public static EpicAccountId FromString(Utf8String accountIdString) { }

	public bool IsValid() { }

	public static EpicAccountId op_Explicit(Utf8String accountIdString) { }

	public static Utf8String op_Explicit(EpicAccountId accountId) { }

	public Result ToString(out Utf8String outBuffer) { }

	public virtual string ToString() { }

	public virtual string ToString(string format, IFormatProvider formatProvider) { }

}

