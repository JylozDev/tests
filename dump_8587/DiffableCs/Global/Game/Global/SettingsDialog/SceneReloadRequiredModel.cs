namespace Game.Global.SettingsDialog;

public class SceneReloadRequiredModel
{
	private interface ITrackedSetting
	{

		public bool HasChanged
		{
			 get { } //Length: 0
		}

		public void Capture() { }

		public bool get_HasChanged() { }

	}

	private class TrackedSetting : ITrackedSetting
	{
		private readonly IChangeBufferValue<TValue> _value; //Field offset: 0x0
		private TValue _capturedValue; //Field offset: 0x0

		public override bool HasChanged
		{
			 get { } //Length: 404
		}

		public TrackedSetting`1(IChangeBufferValue<TValue> value) { }

		public override void Capture() { }

		public override bool get_HasChanged() { }

	}

	private readonly List<ITrackedSetting> _trackedSettings; //Field offset: 0x10

	public bool IsSceneReloadRequired
	{
		 get { } //Length: 183
	}

	public SceneReloadRequiredModel() { }

	public void CaptureSnapshot() { }

	public void Clear() { }

	public bool get_IsSceneReloadRequired() { }

	public void Track(IChangeBufferValue<TValue> value) { }

}

