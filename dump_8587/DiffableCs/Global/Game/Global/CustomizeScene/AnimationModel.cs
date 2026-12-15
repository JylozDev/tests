namespace Game.Global.CustomizeScene;

public class AnimationModel
{
	public AnimationType AnimationState; //Field offset: 0x10
	public Int32[] AnimationActionIndexes; //Field offset: 0x18
	public float Cooldown; //Field offset: 0x20

	public AnimationModel() { }

}

