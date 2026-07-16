using UnityEngine;

[CreateAssetMenu(fileName = "PlaneSettings", menuName = "Scriptable Objects/PlaneSettings",order =0)]
public class PlaneSettings : ScriptableObject
{
    [Header("Physics")]
    [SerializeField] float thrust = 10f;

    [Tooltip("Pitch, Yaw, Roll")]
    [SerializeField] private Vector3 turnTorque = new(90f, 25f, 45f);

    [Tooltip("Multiplier for all forces")]
    [SerializeField] private float forceMult = 10f;
    [SerializeField] private float yawForceMult = 20;
    [SerializeField] private float mouseSensivity = 0.5f;

    //Getters
    public float Thrust => thrust;
    public Vector3 TurnTorque => turnTorque;
    public float ForceMult => forceMult;
    public float YawForceMult => yawForceMult;
    public float MouseSensivity => mouseSensivity;

}
