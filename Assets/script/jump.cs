using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jump : MonoBehaviour
{
    public bool Jump = true;
    public Rigidbody rb;



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && Jump == true)
        {
            rb.AddForce(Vector3.up * 4, ForceMode.Impulse);
            Jump = false;
        }
        
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "ground")
        {
            Jump = true;
        }
    }
}
