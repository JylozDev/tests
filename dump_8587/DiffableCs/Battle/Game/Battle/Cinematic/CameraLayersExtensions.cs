namespace Game.Battle.Cinematic;

[Extension]
public static class CameraLayersExtensions
{
	private static readonly int _entityMask; //Field offset: 0x0

	private static CameraLayersExtensions() { }

	[Extension]
	public static void SetVisibleDynamicEntities(Camera camera, bool visible) { }

	[Extension]
	public static void SetVisibleIntroEntities(Camera camera, bool visible) { }

}

