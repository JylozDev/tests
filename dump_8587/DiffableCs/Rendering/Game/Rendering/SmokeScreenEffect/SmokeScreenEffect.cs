namespace Game.Rendering.SmokeScreenEffect;

public static class SmokeScreenEffect
{
	private static readonly Dictionary<Camera, SmokeScreenPropertiesRuntime> _properties; //Field offset: 0x0

	private static SmokeScreenEffect() { }

	internal static SmokeScreenPropertiesRuntime GetProperties(Camera camera, SmokeScreenSettings settings) { }

	public static void Remove(Camera camera) { }

	public static void Set(Camera camera, SmokeScreenPropertiesRuntime properties) { }

	public static bool TryGetPropertiesForCamera(Camera camera, out SmokeScreenPropertiesRuntime properties) { }

}

