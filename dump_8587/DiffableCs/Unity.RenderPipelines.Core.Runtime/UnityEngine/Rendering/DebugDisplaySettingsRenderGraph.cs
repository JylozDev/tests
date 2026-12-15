namespace UnityEngine.Rendering;

internal class DebugDisplaySettingsRenderGraph : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
{
	[DisplayInfo(name = "Rendering", order = 10)]
	private class SettingsPanel : DebugDisplaySettingsPanel
	{

		public SettingsPanel(DebugDisplaySettingsRenderGraph _) { }

	}


	public override bool AreAnySettingsActive
	{
		 get { } //Length: 490
	}

	public DebugDisplaySettingsRenderGraph() { }

	public override bool get_AreAnySettingsActive() { }

	private override IDebugDisplaySettingsPanelDisposable UnityEngine.Rendering.IDebugDisplaySettingsData.CreatePanel() { }

}

