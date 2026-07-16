using UnityEngine;

public class Bomb : MonoBehaviour
{



    private void OnTriggerEnter(Collider other)
    {
      
        if (other.CompareTag("Player"))
        {
           
            Debug.Log("<color=orange><b>BOOM!</b></color> Hai preso in pieno una bomba! HAI PERSO.");
        }





      
        GameOver();



        }
    private void GameOver()
    {
        Destroy(gameObject);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif

    }
}
