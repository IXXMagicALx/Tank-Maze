using UnityEngine;

public class EffectAutoDestroyScript : MonoBehaviour
{
    public float time = 1;

    void Start()
    {
        Destroy(this.gameObject, time);
    }
}
