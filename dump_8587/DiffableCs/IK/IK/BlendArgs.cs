namespace IK;

public class BlendArgs : IDisposable
{
	public static readonly BlendArgs Default; //Field offset: 0x0
	private readonly Dictionary<BlendArg, Single> _floats; //Field offset: 0x10

	private static BlendArgs() { }

	public BlendArgs() { }

	public override void Dispose() { }

	public float GetFloat(BlendArg parameter) { }

	internal static int GetHashcode(BlendArg blendArg, float x, float y) { }

	internal static int GetHashCode(BlendArg blendArg, float x) { }

	public void SetFloat(BlendArg parameter, float value) { }

}

