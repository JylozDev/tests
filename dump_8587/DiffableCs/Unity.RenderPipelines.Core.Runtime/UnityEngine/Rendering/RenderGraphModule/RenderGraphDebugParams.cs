namespace UnityEngine.Rendering.RenderGraphModule;

internal class RenderGraphDebugParams : IDebugDisplaySettingsQuery
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__14_8; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <GetWidgetList>b__14_8() { }

	}

	private static class Strings
	{
		public static readonly NameAndTooltip ClearRenderTargetsAtCreation; //Field offset: 0x0
		public static readonly NameAndTooltip ClearRenderTargetsAtFree; //Field offset: 0x10
		public static readonly NameAndTooltip DisablePassCulling; //Field offset: 0x20
		public static readonly NameAndTooltip DisablePassMerging; //Field offset: 0x30
		public static readonly NameAndTooltip ImmediateMode; //Field offset: 0x40
		public static readonly NameAndTooltip EnableLogging; //Field offset: 0x50
		public static readonly NameAndTooltip LogFrameInformation; //Field offset: 0x60
		public static readonly NameAndTooltip LogResources; //Field offset: 0x70

		private static Strings() { }

	}

	private Widget[] m_DebugItems; //Field offset: 0x10
	private Panel m_DebugPanel; //Field offset: 0x18
	public bool clearRenderTargetsAtCreation; //Field offset: 0x20
	public bool clearRenderTargetsAtRelease; //Field offset: 0x21
	public bool disablePassCulling; //Field offset: 0x22
	public bool disablePassMerging; //Field offset: 0x23
	public bool immediateMode; //Field offset: 0x24
	public bool logFrameInformation; //Field offset: 0x25
	public bool logResources; //Field offset: 0x26

	public override bool AreAnySettingsActive
	{
		 get { } //Length: 46
	}

	public bool enableLogging
	{
		 get { } //Length: 13
	}

	public RenderGraphDebugParams() { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__14_0() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__14_1(bool value) { }

	[CompilerGenerated]
	private void <GetWidgetList>b__14_10(bool value) { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__14_11() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__14_12() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__14_13() { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__14_2() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__14_3(bool value) { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__14_4() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__14_5(bool value) { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__14_6() { }

	[CompilerGenerated]
	private void <GetWidgetList>b__14_7(bool value) { }

	[CompilerGenerated]
	private bool <GetWidgetList>b__14_9() { }

	public override bool get_AreAnySettingsActive() { }

	public bool get_enableLogging() { }

	internal List<Widget> GetWidgetList(string name) { }

	private bool IsImmediateModeSupported() { }

	public void RegisterDebug(string name, Panel debugPanel = null) { }

	internal void Reset() { }

	public void ResetLogging() { }

	public void UnRegisterDebug(string name) { }

}

