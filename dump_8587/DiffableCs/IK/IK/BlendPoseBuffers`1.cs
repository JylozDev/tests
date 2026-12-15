namespace IK;

internal static class BlendPoseBuffers
{
	private static readonly Dictionary<BlendArgs, Dictionary`2<Int32, ValueTuple`2<T, Int32>>> _buffer; //Field offset: 0x0

	private static BlendPoseBuffers`1() { }

	private static void Clear(BlendArgs blendArgs) { }

	public static T GetData(BlendArgs blendArgs, int instanceOfData) { }

	internal static int GetHash(BlendArgs blendArgs, int instanceOfData) { }

	public static void SetData(BlendArgs blendArgs, int instanceOfData, T data, int argsHash) { }

}

