namespace UnityEngine.LowLevelPhysics2D;

[RequiredByNativeCode]
public sealed class PhysicsLowLevelSettings2D : ScriptableObject
{
	[Header("Layers")]
	[SerializeField]
	private LayerNames m_PhysicsLayerNames; //Field offset: 0x18
	[SerializeField]
	private bool m_UseFullLayers; //Field offset: 0x20
	[Header("Default Definitions")]
	[SerializeField]
	private PhysicsWorldDefinition m_PhysicsWorldDefinition; //Field offset: 0x24
	[SerializeField]
	private PhysicsBodyDefinition m_PhysicsBodyDefinition; //Field offset: 0x35C
	[SerializeField]
	private PhysicsShapeDefinition m_PhysicsShapeDefinition; //Field offset: 0x3A0
	[SerializeField]
	private PhysicsChainDefinition m_PhysicsChainDefinition; //Field offset: 0x3F0
	[SerializeField]
	private PhysicsDistanceJointDefinition m_PhysicsDistanceJointDefinition; //Field offset: 0x430
	[SerializeField]
	private PhysicsFixedJointDefinition m_PhysicsFixedJointDefinition; //Field offset: 0x4A8
	[SerializeField]
	private PhysicsHingeJointDefinition m_PhysicsHingeJointDefinition; //Field offset: 0x500
	[SerializeField]
	private PhysicsRelativeJointDefinition m_PhysicsRelativeJointDefinition; //Field offset: 0x570
	[SerializeField]
	private PhysicsSliderJointDefinition m_PhysicsSliderJointDefinition; //Field offset: 0x5E4
	[SerializeField]
	private PhysicsWheelJointDefinition m_PhysicsWheelJointDefinition; //Field offset: 0x654
	[Header("Globals")]
	[Range(1, 64)]
	[SerializeField]
	private int m_ConcurrentSimulations; //Field offset: 0x6C0
	[Min(1E-05)]
	[SerializeField]
	private float m_LengthUnitsPerMeter; //Field offset: 0x6C4
	[SerializeField]
	private bool m_DrawInBuild; //Field offset: 0x6C8
	[SerializeField]
	private bool m_BypassLowLevel; //Field offset: 0x6C9

	public bool bypassLowLevel
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[Range(1, 64)]
	public int concurrentSimulations
	{
		 get { } //Length: 7
		 set { } //Length: 39
	}

	public bool drawInBuild
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float lengthUnitsPerMeter
	{
		 get { } //Length: 9
		 set { } //Length: 23
	}

	public PhysicsBodyDefinition physicsBodyDefinition
	{
		 get { } //Length: 56
		 set { } //Length: 53
	}

	public PhysicsChainDefinition physicsChainDefinition
	{
		 get { } //Length: 47
		 set { } //Length: 44
	}

	public LayerNames physicsLayerNames
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public PhysicsShapeDefinition physicsShapeDefinition
	{
		 get { } //Length: 58
		 set { } //Length: 55
	}

	public PhysicsWorldDefinition physicsWorldDefinition
	{
		 get { } //Length: 144
		 set { } //Length: 130
	}

	public bool useFullLayers
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public PhysicsLowLevelSettings2D() { }

	public bool get_bypassLowLevel() { }

	public int get_concurrentSimulations() { }

	public bool get_drawInBuild() { }

	public float get_lengthUnitsPerMeter() { }

	public PhysicsBodyDefinition get_physicsBodyDefinition() { }

	public PhysicsChainDefinition get_physicsChainDefinition() { }

	public LayerNames get_physicsLayerNames() { }

	public PhysicsShapeDefinition get_physicsShapeDefinition() { }

	public PhysicsWorldDefinition get_physicsWorldDefinition() { }

	public bool get_useFullLayers() { }

	[RequiredByNativeCode]
	private bool GetBypassLowLevel() { }

	[RequiredByNativeCode]
	private int GetConcurrentSimulations() { }

	[RequiredByNativeCode]
	private bool GetDrawInBuild() { }

	[RequiredByNativeCode]
	private float GetLengthUnitsPerMeter() { }

	[RequiredByNativeCode]
	private void GetPhysicsBodyDefinition(out PhysicsBodyDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsChainDefinition(out PhysicsChainDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsDistanceJointDefinition(out PhysicsDistanceJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsFixedJointDefinition(out PhysicsFixedJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsHingeJointDefinition(out PhysicsHingeJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsLayerNames(out LayerNames layerNames) { }

	[RequiredByNativeCode]
	private void GetPhysicsRelativeJointDefinition(out PhysicsRelativeJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsShapeDefinition(out PhysicsShapeDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsSliderJointDefinition(out PhysicsSliderJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsWheelJointDefinition(out PhysicsWheelJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsWorldDefinition(out PhysicsWorldDefinition definition) { }

	[RequiredByNativeCode]
	private bool GetUseFullLayers() { }

	private void Reset() { }

	public void set_bypassLowLevel(bool value) { }

	public void set_concurrentSimulations(int value) { }

	public void set_drawInBuild(bool value) { }

	public void set_lengthUnitsPerMeter(float value) { }

	public void set_physicsBodyDefinition(PhysicsBodyDefinition value) { }

	public void set_physicsChainDefinition(PhysicsChainDefinition value) { }

	public void set_physicsLayerNames(LayerNames value) { }

	public void set_physicsShapeDefinition(PhysicsShapeDefinition value) { }

	public void set_physicsWorldDefinition(PhysicsWorldDefinition value) { }

	public void set_useFullLayers(bool value) { }

}

