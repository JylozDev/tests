namespace Kefir.LayoutWrap;

public static class LayoutUtilityWrap
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ILayoutElement, Single> <>9__6_0; //Field offset: 0x8
		public static Func<ILayoutElement, Single> <>9__7_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal float <GetPreferredHeight>b__7_0(ILayoutElement e) { }

		internal float <GetPreferredWidth>b__6_0(ILayoutElement e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public float parentMax; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal float <GetMaxWidth>b__0(ILayoutElement e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public float parentMax; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal float <GetMaxHeight>b__0(ILayoutElement e) { }

	}


	private static float GetHeight(ILayoutElement e, float parentMax) { }

	public static float GetLayoutPropertyMinValue(RectTransform rect, Func<ILayoutElement, Single> property, float defaultValue) { }

	public static float GetMaxHeight(RectTransform rect) { }

	public static float GetMaxSize(RectTransform rect, int axis) { }

	public static float GetMaxWidth(RectTransform rect) { }

	public static float GetMinimalPreferredSize(RectTransform rect, int axis) { }

	public static float GetPreferredHeight(RectTransform rect) { }

	public static float GetPreferredWidth(RectTransform rect) { }

	private static float GetWidth(ILayoutElement e, float parentMax) { }

}

