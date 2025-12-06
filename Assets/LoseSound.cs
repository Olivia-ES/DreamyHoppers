using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoseSound : MonoBehaviour
{

      public AudioSource myAudioSource;
      public AudioClip myAudioClip;


      private void OnCollisionEnter2D(Collision2D collision2D)
    {
        myAudioSource.PlayOneShot(myAudioClip);
    }

   
}
