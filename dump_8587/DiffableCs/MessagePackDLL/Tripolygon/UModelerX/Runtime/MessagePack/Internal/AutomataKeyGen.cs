namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

public static class AutomataKeyGen
{
	internal sealed class PointerDelegate : MulticastDelegate
	{

		public PointerDelegate`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ref T p, ref int rest, AsyncCallback callback, object object) { }

		public override ulong EndInvoke(ref T p, ref int rest, IAsyncResult result) { }

		public override ulong Invoke(ref T p, ref int rest) { }

	}

	private static MethodInfo dynamicGetKeyMethod; //Field offset: 0x0
	private static readonly object gate; //Field offset: 0x8
	private static DynamicAssembly dynamicAssembly; //Field offset: 0x10

	private static AutomataKeyGen() { }

	public static MethodInfo GetGetKeyMethod() { }

	public static ulong GetKeySafe(Byte[] bytes, ref int offset, ref int rest) { }

}

