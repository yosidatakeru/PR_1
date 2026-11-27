using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletEffect : MonoBehaviour
{
    // Start is called before the first frame update

    public ParticleSystem bulletEffect;


    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyWoll"))
        {
            bulletEffect.Play();
        }
    }
}
