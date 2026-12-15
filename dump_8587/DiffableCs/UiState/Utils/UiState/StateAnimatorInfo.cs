namespace Utils.UiState;

public class StateAnimatorInfo : StateInfo<Animator>
{
	internal class ParameterInfo
	{
		[SerializeField]
		private string _name; //Field offset: 0x10
		[SerializeField]
		private AnimatorControllerParameterType _type; //Field offset: 0x18
		[SerializeField]
		private float _floatValue; //Field offset: 0x1C
		[SerializeField]
		private int _intValue; //Field offset: 0x20
		[SerializeField]
		private bool _boolValue; //Field offset: 0x24
		private int _hash; //Field offset: 0x28

		public bool BoolValue
		{
			 get { } //Length: 5
			 set { } //Length: 4
		}

		public float FloatValue
		{
			 get { } //Length: 6
			 set { } //Length: 6
		}

		public int Hash
		{
			 get { } //Length: 44
		}

		public int IntValue
		{
			 get { } //Length: 4
			 set { } //Length: 4
		}

		public string Name
		{
			 get { } //Length: 5
			 set { } //Length: 35
		}

		public AnimatorControllerParameterType Type
		{
			 get { } //Length: 4
			 set { } //Length: 4
		}

		public ParameterInfo() { }

		public void Apply(Animator target) { }

		public bool get_BoolValue() { }

		public float get_FloatValue() { }

		public int get_Hash() { }

		public int get_IntValue() { }

		public string get_Name() { }

		public AnimatorControllerParameterType get_Type() { }

		public void set_BoolValue(bool value) { }

		public void set_FloatValue(float value) { }

		public void set_IntValue(int value) { }

		public void set_Name(string value) { }

		public void set_Type(AnimatorControllerParameterType value) { }

		public void Take(Animator target) { }

	}

	[SerializeField]
	private string _playStateName; //Field offset: 0x18
	[SerializeField]
	private float _crossFadeDuration; //Field offset: 0x20
	[SerializeField]
	private ParameterInfo[] _parameters; //Field offset: 0x28

	public float CrossFadeDuration
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public ParameterInfo[] Parameters
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string PlayStateName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public StateAnimatorInfo() { }

	public virtual void Apply(Animator target) { }

	public float get_CrossFadeDuration() { }

	public ParameterInfo[] get_Parameters() { }

	public string get_PlayStateName() { }

	public void set_CrossFadeDuration(float value) { }

	public void set_Parameters(ParameterInfo[] value) { }

	public void set_PlayStateName(string value) { }

	public virtual void Take(Animator target) { }

}

