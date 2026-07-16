using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyKamikaze : MonoBehaviour
{
   
    [SerializeField] private float speed = 4f;
    private Transform _target;
    protected bool isDead = false;
    [SerializeField] protected AudioClip suonoMorte;
    protected AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        FindActivePlayer();
    }

    private void Update()
    {
       
        ControllaTastoR();

        if (_target == null || !_target.gameObject.activeInHierarchy)
        {
            FindActivePlayer();
            return;
        }

     
        transform.position = Vector3.MoveTowards(transform.position, _target.position, speed * Time.deltaTime);
        transform.LookAt(_target);
    }

    private void FindActivePlayer()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in players)
        {
            if (player.activeInHierarchy)
            {
                _target = player.transform;
                return;
            }
        }
    }

   
   
    public void ControllaTastoR()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Debug.Log("<color=green><b>Ti sei salvato!</b></color>");
            Die();
        }
    }

    protected void Die()
    {
        if (isDead) return;
        isDead = true;

       
        if (TryGetComponent<Collider>(out Collider col)) col.enabled = false;

       
        Renderer[] meshFigli = GetComponentsInChildren<Renderer>();
        foreach (Renderer mesh in meshFigli)
        {
            mesh.enabled = false;
        }

  
        if (audioSource != null && suonoMorte != null)
        {
            audioSource.PlayOneShot(suonoMorte);
            Destroy(gameObject, suonoMorte.length);
        }
        else
        {
            Destroy(gameObject);
        }
    }

  
    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Player"))
        {
            other.gameObject.SetActive(false);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        }
    }
}


