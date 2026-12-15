namespace Models.Physics.Delegates;

public static class PhysicsDelegates
{
	internal sealed class Copy : MulticastDelegate
	{

		public Copy`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ref T source, ref T destination, AsyncCallback callback, object object) { }

		public override void EndInvoke(ref T source, ref T destination, IAsyncResult result) { }

		public override void Invoke(ref T source, ref T destination) { }

	}


}

