namespace Models.References.Car.CarTypes;

[DefaultMember("Item")]
public class CarWheels : IReadOnlyList<VehicleWheelDescription>, IEnumerable<VehicleWheelDescription>, IEnumerable, IReadOnlyCollection<VehicleWheelDescription>
{
	[CompilerGenerated]
	private readonly Vector3 <CenterOfMassToWheelBaseCenterOffsetInLocalSpace>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<VehicleWheelDescription> <Values>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <DistanceFromCenterOfMassToForwardAxle>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <DistanceFromCenterOfMassToBackwardAxle>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <EffectiveStaticModifierForForwardWheels>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <EffectiveStaticModifierForBackwardWheels>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <EffectiveStaticLoadOnForwardWheel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <EffectiveStaticLoadOnBackwardWheel>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly float <EffectiveStaticMassOnForwardWheel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <EffectiveStaticMassOnBackwardWheel>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly float <VerticalDistanceFromPivotToGroundInRest>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly float <HeightFromGroundInRest>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly float <VerticalLocalCenterFromGroundInRestRelativeToPivot>k__BackingField; //Field offset: 0x50

	public VehicleWheelDescription BlWheel
	{
		 get { } //Length: 76
	}

	public VehicleWheelDescription BrWheel
	{
		 get { } //Length: 76
	}

	public Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public override int Count
	{
		 get { } //Length: 70
	}

	public float DistanceFromCenterOfMassToBackwardAxle
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float DistanceFromCenterOfMassToForwardAxle
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EffectiveStaticLoadOnBackwardWheel
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EffectiveStaticLoadOnForwardWheel
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EffectiveStaticMassOnBackwardWheel
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EffectiveStaticMassOnForwardWheel
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EffectiveStaticModifierForBackwardWheels
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EffectiveStaticModifierForForwardWheels
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public VehicleWheelDescription FlWheel
	{
		 get { } //Length: 73
	}

	public VehicleWheelDescription FrWheel
	{
		 get { } //Length: 76
	}

	public float HeightFromGroundInRest
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public override VehicleWheelDescription Item
	{
		 get { } //Length: 84
	}

	public IReadOnlyList<VehicleWheelDescription> Values
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float VerticalDistanceFromPivotToGroundInRest
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float VerticalLocalCenterFromGroundInRestRelativeToPivot
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarWheels(CarPhysics carPhysics, VehicleSuspensionDescription suspensionDescription) { }

	public VehicleWheelDescription get_BlWheel() { }

	public VehicleWheelDescription get_BrWheel() { }

	[CompilerGenerated]
	public Vector3 get_CenterOfMassToWheelBaseCenterOffsetInLocalSpace() { }

	public override int get_Count() { }

	[CompilerGenerated]
	public float get_DistanceFromCenterOfMassToBackwardAxle() { }

	[CompilerGenerated]
	public float get_DistanceFromCenterOfMassToForwardAxle() { }

	[CompilerGenerated]
	public float get_EffectiveStaticLoadOnBackwardWheel() { }

	[CompilerGenerated]
	public float get_EffectiveStaticLoadOnForwardWheel() { }

	[CompilerGenerated]
	public float get_EffectiveStaticMassOnBackwardWheel() { }

	[CompilerGenerated]
	public float get_EffectiveStaticMassOnForwardWheel() { }

	[CompilerGenerated]
	public float get_EffectiveStaticModifierForBackwardWheels() { }

	[CompilerGenerated]
	public float get_EffectiveStaticModifierForForwardWheels() { }

	public VehicleWheelDescription get_FlWheel() { }

	public VehicleWheelDescription get_FrWheel() { }

	[CompilerGenerated]
	public float get_HeightFromGroundInRest() { }

	public override VehicleWheelDescription get_Item(int index) { }

	[CompilerGenerated]
	public IReadOnlyList<VehicleWheelDescription> get_Values() { }

	[CompilerGenerated]
	public float get_VerticalDistanceFromPivotToGroundInRest() { }

	[CompilerGenerated]
	public float get_VerticalLocalCenterFromGroundInRestRelativeToPivot() { }

	public override IEnumerator<VehicleWheelDescription> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

