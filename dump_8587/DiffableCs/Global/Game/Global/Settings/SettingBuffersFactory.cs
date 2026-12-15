namespace Game.Global.Settings;

public static class SettingBuffersFactory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public GameSettingsModel buffers; //Field offset: 0x10
		public SettingsPreset graphicsPreset; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal void <Build>b__0(SettingsQualityDescription value) { }

	}

	private class SetDeterministicValueOnChange
	{
		private readonly IChangeBufferValue<TValue> _bufferToSet; //Field offset: 0x0
		private readonly TValue _valueToSet; //Field offset: 0x0

		public SetDeterministicValueOnChange`1(IChangeBufferValue<TValue> bufferToSet, TValue valueToSet) { }

		public void Set(TAny _) { }

	}


	public static GameSettingsModel Build(SettingsModel settingsModel, SettingsPreset graphicsPreset, AdvancedGameSettings advancedGameSettings, DeviceId deviceModelCurrentDeviceId, out bool needToResetToDefault) { }

	private static void SetGraphicsQuality(SettingsQualityDescription quality, GameSettingsModel buffers, SettingsPreset presets) { }

}

