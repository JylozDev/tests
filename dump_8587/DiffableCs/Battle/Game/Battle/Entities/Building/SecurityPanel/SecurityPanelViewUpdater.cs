namespace Game.Battle.Entities.Building.SecurityPanel;

public class SecurityPanelViewUpdater : IStoppedUpdater
{
	private readonly IStoppedUpdater _updater; //Field offset: 0x10

	public SecurityPanelViewUpdater(SecurityPanelModel panelModel, BattleModel battleModel, IRegisterDisposable registerDisposable, BattleScreenContent screenContent, PersonalNotificationModel personalNotificationModel, ITargetSubsystem targetSubsystem, GlobalUISoundModel uiSoundModel, LocationScreenViewModel locationScreenViewModel, IComponentInstantiateContent<SoundEmitterView> soundEmitterView) { }

	public override void Stop() { }

	public override void Update() { }

}

