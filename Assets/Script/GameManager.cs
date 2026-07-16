using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;


public class GameManager : MonoBehaviour
{

    GameObject _player;

    [SerializeField] private GameObject target;



    [Header("Audio")]

    [SerializeField] private AudioClip scoreSoundClip;



    [Header("Cameras")]

    [SerializeField] CinemachineCamera selectionCamera;

    [SerializeField] CinemachineCamera[] gameCameras;

    [SerializeField][Range(1, 1000)] int howManyRings = 10;

    [SerializeField] bool randomRings = true;



    //Delegates

    public delegate void OnSetupRings(int howManyRings);

    public static event OnSetupRings onSetupRings;

    private int _currentCameraIndex = 0;



    private void Start()

    {

        Cursor.visible = false;

        Cursor.lockState = CursorLockMode.Locked;

    }



    private void OnSelectAirplane(GameObject plane)

    {

        _player = plane;
        _player.tag = "Player";

        // --- AGGIUNTA FONDAMENTALE ---
        Rigidbody rb = _player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false; // Disabilita Kinematic per permettere alla fisica di agire
            rb.useGravity = false;  // Di solito per gli aerei arcade vuoi la gravità spenta
        }
     

        // Abilitiamo il PlaneManager
        var planeManager = _player.GetComponent<PlaneManager>();
        planeManager.enabled = true;

        var selectPlaneScript = FindFirstObjectByType<SelectAirPlane>();
        if (selectPlaneScript != null)
        {
            var menuInput = selectPlaneScript.GetComponent<PlayerInput>();
            if (menuInput != null) menuInput.enabled = false;
        }

        // Forza l'attivazione dell'input
        var playerInput = _player.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            playerInput.enabled = true; // DEVE essere true prima di cambiare mappa!
            playerInput.SwitchCurrentActionMap("Player");
        }


        if (selectionCamera != null) selectionCamera.Priority = -100;




        foreach (CinemachineCamera cam in gameCameras)

        {

            if (cam != null)

            {

                cam.Target.TrackingTarget = _player.transform;

                cam.Target.LookAtTarget = _player.transform;

            }

        }



        // Notifichiamo lo spawn dei ring come facevi prima

        onSetupRings?.Invoke(randomRings ? Random.Range(1, howManyRings + 1) : howManyRings);



        // Setup del ParentConstraint originale

        if (target != null)

        {

            ParentConstraint constraint = target.GetComponent<ParentConstraint>();

            if (constraint != null)

            {

                ConstraintSource constraintSource = new ConstraintSource();

                constraintSource.sourceTransform = _player.transform;

                constraintSource.weight = 1;



                if (constraint.sourceCount == 0)

                {

                    constraint.AddSource(constraintSource);

                }

                else

                {

                    constraint.SetSource(0, constraintSource);

                }

                constraint.constraintActive = true;

            }

        }



        // Notifichiamo lo spawn dei ring

        onSetupRings?.Invoke(randomRings ? Random.Range(1, howManyRings + 1) : howManyRings);



        // 5. CONFIGURIAMO IL PARENT CONSTRAINT IN MODO SICURO

        if (target != null)

        {

            ParentConstraint constraint = target.GetComponent<ParentConstraint>();

            if (constraint != null)

            {

                ConstraintSource constraintSource = new ConstraintSource();

                constraintSource.sourceTransform = _player.transform;

                constraintSource.weight = 1;



                if (constraint.sourceCount == 0)

                {

                    constraint.AddSource(constraintSource);

                }

                else

                {

                    constraint.SetSource(0, constraintSource);

                }



                constraint.constraintActive = true;

            }

        }

    }



    void OnEnable()

    {

        SelectAirPlane.OnSelectAirplane += OnSelectAirplane;

        PlaneManager.onScore += OnScore;

    }



    private void OnDisable()

    {

        SelectAirPlane.OnSelectAirplane -= OnSelectAirplane;

        PlaneManager.onScore -= OnScore;

    }



    private void OnScore()

    {

        if (scoreSoundClip != null && _player != null)

        {

            AudioSource.PlayClipAtPoint(scoreSoundClip, _player.transform.position);

        }

    }



    private void Update()

    {

        if (_player && Mouse.current.rightButton.wasPressedThisFrame)

        {

            SelectGameCamera();

        }

    }



    private void SelectGameCamera()

    {

        if (gameCameras == null || gameCameras.Length == 0) return;



        gameCameras[_currentCameraIndex].Priority = 0;

        _currentCameraIndex = (++_currentCameraIndex) % gameCameras.Length;

        gameCameras[_currentCameraIndex].Priority = 1;

    }

}

