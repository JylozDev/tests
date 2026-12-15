namespace Game.Rendering.BlindedEffect;

public static class BlindedEffect
{
	private static readonly Dictionary<Camera, BlindingPropertiesRuntime> _properties; //Field offset: 0x0

	private static BlindedEffect() { }

	internal static BlindingPropertiesRuntime GetProperties(Camera camera) { }

	public static void Remove(Camera camera) { }

	public static void Set(Camera camera, BlindingPropertiesRuntime properties) { }

	public static bool TryGetPropertiesForCamera(Camera camera, out BlindingPropertiesRuntime properties) { }

}

