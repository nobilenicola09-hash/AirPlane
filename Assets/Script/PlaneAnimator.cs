using UnityEngine;

public class PlaneAnimator : MonoBehaviour
{


    [SerializeField] GameObject prop;
    [SerializeField] GameObject propBlured;
    [SerializeField] float speed = 90;
    [SerializeField] float propMultiplierRatio = 8;
    void Update()
    {
        propBlured.transform.Rotate(speed * Time.deltaTime, 0, 0);
        prop.transform.Rotate(speed * propMultiplierRatio * Time.deltaTime, 0, 0);
    }
}

