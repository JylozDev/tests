namespace Game.Battle.Entities.Player.Updaters;

public class OverrideBlendUpdater : IUpdater
{
	private readonly AnimationStateAssistant _assistant; //Field offset: 0x10

	public OverrideBlendUpdater(AnimationStateAssistant assistant, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__1_0() { }

	private CinemachineBlendDefinition OverrideCinemachineBlend(ICinemachineCamera from, ICinemachineCamera to, CinemachineBlendDefinition defaultBlend, MonoBehaviour owner) { }

	public override void Update() { }

}

