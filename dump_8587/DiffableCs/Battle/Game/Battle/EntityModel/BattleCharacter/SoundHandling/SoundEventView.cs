namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling;

public class SoundEventView : MonoBehaviour
{
	[SerializeField]
	private Event _playEvent; //Field offset: 0x20

	public SoundEventView() { }

	public void PostPlayEvent() { }

	public void StopEvent() { }

}

