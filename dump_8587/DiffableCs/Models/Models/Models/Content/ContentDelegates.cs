namespace Models.Models.Content;

public static class ContentDelegates
{
	internal sealed class TryParse : MulticastDelegate
	{

		public TryParse`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Byte[] bytes, out T content, AsyncCallback callback, object object) { }

		public override bool EndInvoke(out T content, IAsyncResult result) { }

		public override bool Invoke(Byte[] bytes, out T content) { }

	}


}

