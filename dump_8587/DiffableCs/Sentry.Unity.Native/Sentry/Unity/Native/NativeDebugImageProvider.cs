namespace Sentry.Unity.Native;

internal class NativeDebugImageProvider : INativeDebugImageProvider
{

	public NativeDebugImageProvider() { }

	[NullableContext(1)]
	public override IEnumerable<DebugImage> GetDebugImages() { }

}

