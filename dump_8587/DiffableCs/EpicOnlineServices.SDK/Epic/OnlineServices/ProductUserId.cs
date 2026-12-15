namespace Epic.OnlineServices;

public sealed class ProductUserId : Handle
{

	public ProductUserId() { }

	public ProductUserId(IntPtr innerHandle) { }

	public static ProductUserId FromString(Utf8String productUserIdString) { }

	public bool IsValid() { }

	public static ProductUserId op_Explicit(Utf8String productUserIdString) { }

	public static Utf8String op_Explicit(ProductUserId accountId) { }

	public Result ToString(out Utf8String outBuffer) { }

	public virtual string ToString() { }

	public virtual string ToString(string format, IFormatProvider formatProvider) { }

}

