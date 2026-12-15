namespace Game.Battle.Arrest;

[CreateAssetMenu(fileName = "PlayerSurrenderArrestViewDescription", menuName = "ScriptableObjects/ViewDescription/PlayerSurrenderArrestViewDescription", order = 0)]
public class PlayerSurrenderArrestViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private double <SurrenderTimeMilliseconds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <SurrenderAnimationDistance>k__BackingField; //Field offset: 0x20

	public private float SurrenderAnimationDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private double SurrenderTimeMilliseconds
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public PlayerSurrenderArrestViewDescription() { }

	[CompilerGenerated]
	public float get_SurrenderAnimationDistance() { }

	[CompilerGenerated]
	public double get_SurrenderTimeMilliseconds() { }

	[CompilerGenerated]
	private void set_SurrenderAnimationDistance(float value) { }

	[CompilerGenerated]
	private void set_SurrenderTimeMilliseconds(double value) { }

}

