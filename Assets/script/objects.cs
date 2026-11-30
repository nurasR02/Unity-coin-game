using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class objects : MonoBehaviour
{
    
    public int count;
    public int count2;
    public Rigidbody rb;
    public Text score_text;
    public AudioSource sound;
    public AudioClip coin;
    public AudioClip enemy_orange;
    public AudioClip enemy_white;
    public AudioClip enemy_big;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "coin")
        {
            other.gameObject.SetActive(false);
            sound.PlayOneShot(coin);
            sound.volume = 0.2f;
            count++;
            score_text.text = "Your score is " + count.ToString();
        }
        if (other.gameObject.tag == "enemy")
        {
            sound.PlayOneShot(enemy_orange);
            sound.volume = 1f;
            count--;
            score_text.text = "Your score is " + count.ToString();
        }
        if (other.gameObject.tag == "white_enemy")
        {
            sound.PlayOneShot(enemy_white);
            sound.volume = 1f;
            count--;
            score_text.text = "Your score is " + count.ToString();
        }
        if (other.gameObject.tag == "bigcoin")
        {

            other.gameObject.SetActive(false);
            sound.volume = 1f;
            count += 2;
            score_text.text = "Your score is " + count.ToString();
        }

        if (other.gameObject.tag == "bigenemy")
        {
            sound.volume = 1f;
            sound.PlayOneShot(enemy_big);
            other.gameObject.SetActive(true);
            count2 -= 2;
            score_text.text = "Your score is " + count.ToString();
        }
    }
}
