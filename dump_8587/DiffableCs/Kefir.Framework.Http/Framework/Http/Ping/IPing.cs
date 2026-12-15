namespace Framework.Http.Ping;

[NullableContext(1)]
public interface IPing
{

	public IAwaiter<IEither`2<PingError, Int64>> GetPing(IPAddress ipAddress) { }

}

