namespace Framework.Http.Dns;

[NullableContext(1)]
public interface IDns
{

	public IAwaiter<IEither`2<DnsError, IReadOnlyList`1<IPAddress>>> GetHostAddresses(string host) { }

}

