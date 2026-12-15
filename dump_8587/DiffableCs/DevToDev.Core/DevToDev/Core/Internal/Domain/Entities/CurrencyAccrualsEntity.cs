namespace DevToDev.Core.Internal.Domain.Entities;

internal class CurrencyAccrualsEntity
{
	public readonly long UserId; //Field offset: 0x10
	public readonly long UpdateSessionId; //Field offset: 0x18
	public readonly long UpdateTimestamp; //Field offset: 0x20
	public readonly IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> Bought; //Field offset: 0x28
	public readonly IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> Earned; //Field offset: 0x30

	public bool IsEmpty
	{
		 get { } //Length: 111
	}

	public CurrencyAccrualsEntity(long userid, long updateSessionId, long updateTimestamp, IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> bought, IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> earned) { }

	public bool get_IsEmpty() { }

}

