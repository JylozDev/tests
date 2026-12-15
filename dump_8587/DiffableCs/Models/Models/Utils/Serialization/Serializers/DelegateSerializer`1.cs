namespace Models.Utils.Serialization.Serializers;

public class DelegateSerializer : ISerializer<T>
{
	internal sealed class PutDelegate : MulticastDelegate
	{

		public PutDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IBinaryWriteStream stream, T value, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(IBinaryWriteStream stream, T value) { }

	}

	internal sealed class TryGetDelegate : MulticastDelegate
	{

		public TryGetDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IBinaryReadStream stream, out T value, AsyncCallback callback, object object) { }

		public override bool EndInvoke(out T value, IAsyncResult result) { }

		public override bool Invoke(IBinaryReadStream stream, out T value) { }

	}

	private readonly PutDelegate<T> _putAction; //Field offset: 0x0
	private readonly TryGetDelegate<T> _tryGetFunc; //Field offset: 0x0

	public DelegateSerializer`1(PutDelegate<T> putAction, TryGetDelegate<T> tryGetFunc) { }

	public override void Put(T value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out T value) { }

}

