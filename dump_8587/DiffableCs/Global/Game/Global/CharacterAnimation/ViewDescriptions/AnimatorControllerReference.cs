namespace Game.Global.CharacterAnimation.ViewDescriptions;

public class AnimatorControllerReference
{
	[SerializeField]
	private AnimatorLayerValue _layer; //Field offset: 0x10
	[SerializeField]
	private RuntimeAnimatorController _controller; //Field offset: 0x18

	public RuntimeAnimatorController Controller
	{
		 get { } //Length: 5
	}

	public BattleCharacterAnimatorLayerDescription Layer
	{
		 get { } //Length: 221
	}

	public string LayerId
	{
		 get { } //Length: 27
	}

	public AnimatorControllerReference() { }

	public RuntimeAnimatorController get_Controller() { }

	public BattleCharacterAnimatorLayerDescription get_Layer() { }

	public string get_LayerId() { }

}

