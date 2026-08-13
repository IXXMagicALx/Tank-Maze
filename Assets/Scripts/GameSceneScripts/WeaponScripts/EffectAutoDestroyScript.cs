using UnityEngine;

public class EffectAutoDestroyScript : MonoBehaviour
{
    public float time = 1;

    void Update()
    {
        Destroy(this.gameObject, time);
    }
}
