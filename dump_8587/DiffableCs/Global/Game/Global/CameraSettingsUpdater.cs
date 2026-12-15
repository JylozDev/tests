namespace Game.Global;

public class CameraSettingsUpdater : IUpdater
{
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x10
	private readonly UniversalAdditionalCameraData _cameraData; //Field offset: 0x18
	private readonly Volume[] _postProcessingVolumes; //Field offset: 0x20
	private readonly DepthOfField _depthOfField; //Field offset: 0x28

	public CameraSettingsUpdater(InBattleSettingsModel inBattleSettingsModel, UniversalAdditionalCameraData cameraData, Volume[] postProcessingVolumes, DepthOfField depthOfField) { }

	public override void Update() { }

}

