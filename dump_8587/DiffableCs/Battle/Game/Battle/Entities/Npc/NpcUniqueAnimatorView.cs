namespace Game.Battle.Entities.Npc;

public class NpcUniqueAnimatorView : MonoBehaviour
{
	private readonly int _seriesIndex; //Field offset: 0x20
	private readonly int _action; //Field offset: 0x24
	[SerializeField]
	public float SeriesDurationTimer; //Field offset: 0x28
	[SerializeField]
	public float ShootActionTimer; //Field offset: 0x2C
	[SerializeField]
	public int SeriesCount; //Field offset: 0x30
	[SerializeField]
	private Animator _animator; //Field offset: 0x38
	private float _resetSeriesTime; //Field offset: 0x40
	private float _shootActionTime; //Field offset: 0x44

	public NpcUniqueAnimatorView() { }

	public void PlayAction() { }

	public void SetSeries(int seriesIndex) { }

}

