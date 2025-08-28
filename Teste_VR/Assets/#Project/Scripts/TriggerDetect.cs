using UnityEngine;

public class TriggerDetect : MonoBehaviour
{
    [SerializeField]
    private string tagName;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagName))
        {
            Debug.Log($"Coucou {other.name}");
            
        }
    }
}
