using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(AudioSource))]
public class SelectAirPlane : MonoBehaviour
{
    [SerializeField] GameObject[] planes;
    [SerializeField] private AudioClip changeSound;
    [SerializeField] private AudioClip selectSound;
    private CinemachineCamera _cvc;
    private CinemachineSplineDolly _dolly;
    private int _knots;
    private float _position = 0;
    public delegate void SelectAirplaneDelegate(GameObject plane);
    public static event SelectAirplaneDelegate OnSelectAirplane;
    private AudioSource _aso => GetComponent<AudioSource>(); 
    private void Start()
    {
        _cvc = GetComponent<CinemachineCamera>();
        _dolly = GetComponent<CinemachineSplineDolly>();
        _knots = _dolly.Spline.Spline.Knots.Count();
        _dolly.CameraPosition = _position; 
        _cvc.LookAt = planes[(int)_position].transform;
    }
    public void OnMove(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            _position -= (int)ctx.ReadValue<Vector2>().x;
           


            _position = Mathf.Clamp(_position, 0, _knots - 1); 
            
            _dolly.CameraPosition = _position; 
            _cvc.LookAt = planes[(int)_position].transform;
            _aso.clip = changeSound;
            _aso.Play();
        }
    }
    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            int indiceInvertito = (planes.Length - 1) - (int)_position;
            GameObject selectedAirplane = planes[indiceInvertito];

        
            _cvc.LookAt = selectedAirplane.transform;
            _cvc.Follow = selectedAirplane.transform; 

         
            if (_dolly != null) _dolly.enabled = false;

            foreach (var plane in planes)
            {
                if (plane != selectedAirplane && plane != null) Destroy(plane, 0.1f);
            }

            _aso.clip = selectSound;
            _aso.Play();
            OnSelectAirplane?.Invoke(selectedAirplane);

            this.enabled = false;
            Destroy(this, selectSound.length);
        }
    }
}
