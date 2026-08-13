using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float rotateSpeed = 5;

    // Update is called once per frame
    void Update()
    {
        if(this.transform.parent.tag == "Enemy")
           this.transform.Rotate(Vector3.down, rotateSpeed * Time.deltaTime);
        else
        this.transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    }
}
