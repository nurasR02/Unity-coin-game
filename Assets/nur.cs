using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class nur : MonoBehaviour
{
    public int count;
    public int count2;  
    public Rigidbody rb;
    public Text score_text;
    public bool Jump = true;
    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && Jump == true )
        {
            rb.AddForce(Vector3.up * 4, ForceMode.Impulse);
            Jump = false;
        }
        if (count == 12)
        {
            score_text.text = "you win";
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.tag == "coin")
        {
            other.gameObject.SetActive(false);
            count++;
            score_text.text = "Your score is " + count.ToString();
        }
        if (other.gameObject.tag == "enemy")
        {
            count--;
            score_text.text = "Your score is " + count.ToString();
        }
      if (other.gameObject.tag == "ground")
        {
            Jump = true;
        }

        /*
        if (other.gameObject.tag == "coin")
        {
           other.gameObject.SetActive(false);
            count ++;
            print("you collected "+ count+" coins");
        }

        if (other.gameObject.tag == "enemy")
        {
            other.gameObject.SetActive(true);
            count2--;
            print("coin" + count2+" stolen");
        }

        if (other.gameObject.tag == "bigcoin")
        {
            other.gameObject.SetActive(false);
            count+=2;
            print("you collected " + count + " coins");
        }

        if (other.gameObject.tag == "bigenemy")
        {
            other.gameObject.SetActive(false);
            count2-=2;
            print("coin" + count2 + " stolen");
        }*/
    }
}