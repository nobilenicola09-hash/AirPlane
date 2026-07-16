using UnityEngine;
using UnityEngine.InputSystem;

    [RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class PlaneManager : MonoBehaviour
{
   
        [SerializeField] PlaneSettings planeSettings;
        private float _thrust = 10f;
        private Vector3 _turnTorque = new(90f, 25f, 45f);
        private float _forceMult = 10f;
        private float _yawForceMult = 20;
        private float _mouseSensivity = 0.5f;
       
        private float _pitch = 0f;
        private float _yaw = 0f;
        private float _roll = 0f;
       
        private Rigidbody _rigidBody;
        private bool _rollOverride = false;
        private bool _pitchOverride = false;
        private float _keyboardRoll;
        private float _keyboardPitch;
        private float _mouseYaw;
        
        public delegate void OnScore();
        public static event OnScore onScore;
        private void Start()
        {
            _rigidBody = GetComponent<Rigidbody>();
            
            _thrust = planeSettings.Thrust;
            _turnTorque = planeSettings.TurnTorque;
            _forceMult = planeSettings.ForceMult;
            _yawForceMult = planeSettings.YawForceMult;
            _mouseSensivity = planeSettings.MouseSensivity;
        
      

       
        var input = GetComponent<PlayerInput>();
        if (input != null)
        {
            input.neverAutoSwitchControlSchemes = false;
            input.ActivateInput();
        }
    }

    public void OnMove(InputValue value)
    {
        _keyboardRoll = value.Get<Vector2>().x;
        _keyboardPitch = value.Get<Vector2>().y;
    }
    public void OnLook(InputValue value)
    {
        _keyboardRoll = value.Get<Vector2>().x * _mouseSensivity;
        _keyboardPitch = value.Get<Vector2>().y * _mouseSensivity;
    }
    private void Update()
    {
        _rollOverride = false;
        _pitchOverride = false;
        if (Mathf.Abs(_keyboardRoll) > .25f)
        {
            _rollOverride = true;
        }
        if (Mathf.Abs(_keyboardPitch) > .25f)
        {
            _pitchOverride = true;
            _rollOverride = true;
        }
     
        float autoYaw = 0f;
        float autoPitch = 0f;
        float autoRoll = 0f;
        _yaw = autoYaw;
        _pitch = _pitchOverride ? _keyboardPitch : autoPitch;
        _roll = _rollOverride ? _keyboardRoll : autoRoll;
    }
    private void FixedUpdate()
    {
      
        _rigidBody.AddRelativeForce(-Vector3.up * (_thrust * _forceMult), ForceMode.Force);

       
        Vector3 torqueForces = new Vector3(
            _turnTorque.x * _pitch,
            _turnTorque.y * _yaw * _yawForceMult,
            _turnTorque.z * _roll
        ) * _forceMult;

        _rigidBody.AddRelativeTorque(torqueForces, ForceMode.Force);

        

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ring"))
        {
            onScore?.Invoke();
            Destroy(other.gameObject, 0.1f);
        }
    }
}



