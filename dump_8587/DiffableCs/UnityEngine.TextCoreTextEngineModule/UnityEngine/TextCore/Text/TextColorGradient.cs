namespace UnityEngine.TextCore.Text;

[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[NativeHeader("Modules/TextCoreTextEngine/TextColorGradient.h")]
public class TextColorGradient : ScriptableObject
{
	private const ColorGradientMode k_DefaultColorMode = 3; //Field offset: 0x0
	private static readonly Color k_DefaultColor; //Field offset: 0x0
	public ColorGradientMode colorMode; //Field offset: 0x18
	public Color topLeft; //Field offset: 0x1C
	public Color topRight; //Field offset: 0x2C
	public Color bottomLeft; //Field offset: 0x3C
	public Color bottomRight; //Field offset: 0x4C
	private IntPtr m_NativeInstance; //Field offset: 0x60

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal IntPtr nativeInstance
	{
		internal get { } //Length: 400
	}

	private static TextColorGradient() { }

	public TextColorGradient() { }

	public TextColorGradient(Color color) { }

	public TextColorGradient(Color color0, Color color1, Color color2, Color color3) { }

	private static IntPtr CreateNative(Color32 tl, Color32 tr, Color32 bl, Color32 br, IntPtr managedObject) { }

	private static IntPtr CreateNative_Injected(in Color32 tl, in Color32 tr, in Color32 bl, in Color32 br, IntPtr managedObject) { }

	private static void DestroyNative(IntPtr nativeInstance, IntPtr managedObject) { }

	internal IntPtr get_nativeInstance() { }

	internal void MarkNativeDirty() { }

	private void OnDisable() { }

	private void OnValidate() { }

	private static void UpdateNative(IntPtr instance, Color32 tl, Color32 tr, Color32 bl, Color32 br) { }

	private static void UpdateNative_Injected(IntPtr instance, in Color32 tl, in Color32 tr, in Color32 bl, in Color32 br) { }

}

