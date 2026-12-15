namespace LODGroupQuality;

public static class MaterialSettings
{
	internal abstract class CharacterMaterialTuner
	{

		public abstract MaterialStrategyHolder Bag
		{
			 get { } //Length: 0
		}

		public abstract MaterialStrategyHolder Beard
		{
			 get { } //Length: 0
		}

		public abstract MaterialStrategyHolder Body
		{
			 get { } //Length: 0
		}

		public abstract MaterialStrategyHolder Hair
		{
			 get { } //Length: 0
		}

		public abstract MaterialStrategyHolder Head
		{
			 get { } //Length: 0
		}

		public abstract MaterialStrategyHolder Keychain
		{
			 get { } //Length: 0
		}

		public abstract MaterialStrategyHolder Mask
		{
			 get { } //Length: 0
		}

		protected CharacterMaterialTuner() { }

		public abstract MaterialStrategyHolder get_Bag() { }

		public abstract MaterialStrategyHolder get_Beard() { }

		public abstract MaterialStrategyHolder get_Body() { }

		public abstract MaterialStrategyHolder get_Hair() { }

		public abstract MaterialStrategyHolder get_Head() { }

		public abstract MaterialStrategyHolder get_Keychain() { }

		public abstract MaterialStrategyHolder get_Mask() { }

	}

	private class InstanceHolder : MaterialStrategyHolder
	{

		public virtual MaterialStrategy Strategy
		{
			 get { } //Length: 78
		}

		public InstanceHolder() { }

		public virtual MaterialStrategy get_Strategy() { }

	}

	private class InstanceTuner : CharacterMaterialTuner
	{
		[CompilerGenerated]
		private readonly MaterialStrategyHolder <Beard>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly MaterialStrategyHolder <Body>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly MaterialStrategyHolder <Hair>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly MaterialStrategyHolder <Head>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly MaterialStrategyHolder <Bag>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly MaterialStrategyHolder <Mask>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly MaterialStrategyHolder <Keychain>k__BackingField; //Field offset: 0x40

		public virtual MaterialStrategyHolder Bag
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public virtual MaterialStrategyHolder Beard
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public virtual MaterialStrategyHolder Body
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public virtual MaterialStrategyHolder Hair
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public virtual MaterialStrategyHolder Head
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public virtual MaterialStrategyHolder Keychain
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public virtual MaterialStrategyHolder Mask
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public InstanceTuner() { }

		[CompilerGenerated]
		public virtual MaterialStrategyHolder get_Bag() { }

		[CompilerGenerated]
		public virtual MaterialStrategyHolder get_Beard() { }

		[CompilerGenerated]
		public virtual MaterialStrategyHolder get_Body() { }

		[CompilerGenerated]
		public virtual MaterialStrategyHolder get_Hair() { }

		[CompilerGenerated]
		public virtual MaterialStrategyHolder get_Head() { }

		[CompilerGenerated]
		public virtual MaterialStrategyHolder get_Keychain() { }

		[CompilerGenerated]
		public virtual MaterialStrategyHolder get_Mask() { }

	}

	internal abstract class MaterialStrategyHolder : MaterialStrategy
	{

		public abstract MaterialStrategy Strategy
		{
			 get { } //Length: 0
		}

		protected MaterialStrategyHolder() { }

		public virtual Material CreateInstance(Material material) { }

		public virtual void DestroyInstance(Material material) { }

		public abstract MaterialStrategy get_Strategy() { }

	}

	private static readonly MaterialStrategy _instance; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly CharacterMaterialTuner <ManMaterialTuner>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly CharacterMaterialTuner <WomanMaterialTuner>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly MaterialStrategyHolder <Vehicle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly MaterialStrategyHolder <Weapon>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly MaterialStrategyHolder <Environment>k__BackingField; //Field offset: 0x28

	public static MaterialStrategyHolder Environment
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static CharacterMaterialTuner ManMaterialTuner
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MaterialStrategyHolder Vehicle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MaterialStrategyHolder Weapon
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static CharacterMaterialTuner WomanMaterialTuner
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static MaterialSettings() { }

	[CompilerGenerated]
	public static MaterialStrategyHolder get_Environment() { }

	[CompilerGenerated]
	public static CharacterMaterialTuner get_ManMaterialTuner() { }

	[CompilerGenerated]
	public static MaterialStrategyHolder get_Vehicle() { }

	[CompilerGenerated]
	public static MaterialStrategyHolder get_Weapon() { }

	[CompilerGenerated]
	public static CharacterMaterialTuner get_WomanMaterialTuner() { }

}

