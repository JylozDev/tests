namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUI.bindings.h")]
[NativeHeader("Modules/IMGUI/GUISkin.bindings.h")]
public class GUI
{
	internal sealed class WindowFunction : MulticastDelegate
	{

		public WindowFunction(object object, IntPtr method) { }

		public override void Invoke(int id) { }

	}

	private static int s_HotTextField; //Field offset: 0x0
	private static readonly int s_BoxHash; //Field offset: 0x4
	private static readonly int s_ButonHash; //Field offset: 0x8
	private static readonly int s_RepeatButtonHash; //Field offset: 0xC
	private static readonly int s_ToggleHash; //Field offset: 0x10
	private static readonly int s_ButtonGridHash; //Field offset: 0x14
	private static readonly int s_SliderHash; //Field offset: 0x18
	private static readonly int s_BeginGroupHash; //Field offset: 0x1C
	private static readonly int s_ScrollviewHash; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static DateTime <nextScrollStepTime>k__BackingField; //Field offset: 0x28
	private static GUISkin s_Skin; //Field offset: 0x30
	internal static Rect s_ToolTipRect; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static GenericStack <scrollViewStates>k__BackingField; //Field offset: 0x48

	public static Color backgroundColor
	{
		 get { } //Length: 109
		 set { } //Length: 100
	}

	internal static Material blendMaterial
	{
		[FreeFunction("GetGUIBlendMaterial")]
		internal get { } //Length: 117
	}

	internal static Material blitMaterial
	{
		[FreeFunction("GetGUIBlitMaterial")]
		internal get { } //Length: 117
	}

	public static bool changed
	{
		 get { } //Length: 42
		 set { } //Length: 51
	}

	public static Color color
	{
		 get { } //Length: 109
		 set { } //Length: 100
	}

	public static Color contentColor
	{
		 get { } //Length: 109
		 set { } //Length: 100
	}

	public static bool enabled
	{
		 get { } //Length: 42
		 set { } //Length: 51
	}

	public static Matrix4x4 matrix
	{
		 get { } //Length: 129
		 set { } //Length: 82
	}

	internal static DateTime nextScrollStepTime
	{
		[CompilerGenerated]
		internal set { } //Length: 85
	}

	internal static Material roundedRectMaterial
	{
		[FreeFunction("GetGUIRoundedRectMaterial")]
		internal get { } //Length: 117
	}

	internal static Material roundedRectWithColorPerBorderMaterial
	{
		[FreeFunction("GetGUIRoundedRectWithColorPerBorderMaterial")]
		internal get { } //Length: 117
	}

	internal static GenericStack scrollViewStates
	{
		[CompilerGenerated]
		internal get { } //Length: 79
	}

	public static GUISkin skin
	{
		 get { } //Length: 119
		 set { } //Length: 113
	}

	private static GUI() { }

	public static void Box(Rect position, GUIContent content, GUIStyle style) { }

	public static void Box(Rect position, string text, GUIStyle style) { }

	public static void Box(Rect position, string text) { }

	internal static bool CalculateScaledTextureRects(Rect position, ScaleMode scaleMode, float imageAspect, ref Rect outScreenRect, ref Rect outSourceRect) { }

	[RequiredByNativeCode]
	internal static void CallWindowDelegate(WindowFunction func, int id, int instanceID, GUISkin _skin, int forceRect, float width, float height, GUIStyle style) { }

	private static void DoLabel(Rect position, GUIContent content, GUIStyle style) { }

	internal static void DoSetSkin(GUISkin newSkin) { }

	public static void DrawTexture(Rect position, Texture image) { }

	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect) { }

	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, float borderWidth, float borderRadius) { }

	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, float borderRadius) { }

	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses) { }

	internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners) { }

	internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color leftColor, Color topColor, Color rightColor, Color bottomColor, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners) { }

	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode) { }

	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend) { }

	public static Color get_backgroundColor() { }

	private static void get_backgroundColor_Injected(out Color ret) { }

	[FreeFunction("GetGUIBlendMaterial")]
	internal static Material get_blendMaterial() { }

	private static IntPtr get_blendMaterial_Injected() { }

	[FreeFunction("GetGUIBlitMaterial")]
	internal static Material get_blitMaterial() { }

	private static IntPtr get_blitMaterial_Injected() { }

	public static bool get_changed() { }

	public static Color get_color() { }

	private static void get_color_Injected(out Color ret) { }

	public static Color get_contentColor() { }

	private static void get_contentColor_Injected(out Color ret) { }

	public static bool get_enabled() { }

	public static Matrix4x4 get_matrix() { }

	[FreeFunction("GetGUIRoundedRectMaterial")]
	internal static Material get_roundedRectMaterial() { }

	private static IntPtr get_roundedRectMaterial_Injected() { }

	[FreeFunction("GetGUIRoundedRectWithColorPerBorderMaterial")]
	internal static Material get_roundedRectWithColorPerBorderMaterial() { }

	private static IntPtr get_roundedRectWithColorPerBorderMaterial_Injected() { }

	[CompilerGenerated]
	internal static GenericStack get_scrollViewStates() { }

	public static GUISkin get_skin() { }

	public static void Label(Rect position, string text, GUIStyle style) { }

	public static void Label(Rect position, GUIContent content) { }

	public static void Label(Rect position, string text) { }

	public static void Label(Rect position, GUIContent content, GUIStyle style) { }

	public static void set_backgroundColor(Color value) { }

	private static void set_backgroundColor_Injected(in Color value) { }

	public static void set_changed(bool value) { }

	public static void set_color(Color value) { }

	private static void set_color_Injected(in Color value) { }

	public static void set_contentColor(Color value) { }

	private static void set_contentColor_Injected(in Color value) { }

	public static void set_enabled(bool value) { }

	public static void set_matrix(Matrix4x4 value) { }

	[CompilerGenerated]
	internal static void set_nextScrollStepTime(DateTime value) { }

	public static void set_skin(GUISkin value) { }

}

