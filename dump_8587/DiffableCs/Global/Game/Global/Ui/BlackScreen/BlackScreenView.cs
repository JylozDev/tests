namespace Game.Global.UI.BlackScreen;

public class BlackScreenView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private Animation <BlackScreenAnimation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private AnimationClip <EntryBlackscreen>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private AnimationClip <ExitBlackscreen>k__BackingField; //Field offset: 0x30

	public private Animation BlackScreenAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationClip EntryBlackscreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationClip ExitBlackscreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsAnimationPlaying
	{
		 get { } //Length: 29
	}

	public BlackScreenView() { }

	[CompilerGenerated]
	public Animation get_BlackScreenAnimation() { }

	[CompilerGenerated]
	public AnimationClip get_EntryBlackscreen() { }

	[CompilerGenerated]
	public AnimationClip get_ExitBlackscreen() { }

	public bool get_IsAnimationPlaying() { }

	public void PlayBlackScreenEntryAnimation() { }

	public void PlayBlackScreenExitAnimation() { }

	public void ResetBlackScreenAnimation() { }

	[CompilerGenerated]
	private void set_BlackScreenAnimation(Animation value) { }

	[CompilerGenerated]
	private void set_EntryBlackscreen(AnimationClip value) { }

	[CompilerGenerated]
	private void set_ExitBlackscreen(AnimationClip value) { }

}

