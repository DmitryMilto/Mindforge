using UnityEngine;

public class DevGameObject : MonoBehaviour
{
    private void Awake()
    {
#if RT_DEV
        gameObject.SetActive(true);
#else
        gameObject.SetActive(false);
        #endif
        
    }
}