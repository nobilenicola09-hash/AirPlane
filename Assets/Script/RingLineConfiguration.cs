using UnityEngine;
using UnityEngine.Splines;


[RequireComponent(typeof(SplineInstantiate))]
public class RingLineConfiguration : MonoBehaviour
{
    
private SplineInstantiate _splineInstantiate;
    private void Start()
    {
        _splineInstantiate = GetComponent<SplineInstantiate>();
        Debug.Log(_splineInstantiate);
    }
    void OnEnable()
    {
        GameManager.onSetupRings += OnSetupRings;
        if (!_splineInstantiate)
        {
            _splineInstantiate = GetComponent<SplineInstantiate>();
        }
    }
    private void OnSetupRings(int howManyRings)
    {
        
        _splineInstantiate.MinSpacing = howManyRings;
        _splineInstantiate.MaxSpacing = howManyRings;
        _splineInstantiate.SetDirty();
        _splineInstantiate.Randomize();
    }
    private void OnDisable()
    {
        GameManager.onSetupRings -= OnSetupRings;
    }
}

