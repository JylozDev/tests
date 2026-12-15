namespace Sentry.Unity;

[NullableContext(1)]
public interface INativeDebugImageProvider
{

	public IEnumerable<DebugImage> GetDebugImages() { }

}

