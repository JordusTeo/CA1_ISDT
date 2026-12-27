using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Grenade : MonoBehaviour
{
    [Header("Grenade explosion")]
    [SerializeField] private float delay = 3f;
    [SerializeField] private float countdown;
    [SerializeField] private bool hasExploded = false;
    [SerializeField] private GameObject explosionEffect;

    [Header("Explosion forces")]
    [SerializeField] private float blastRadius = 5f;
    [SerializeField] private float explosionForce = 600f;


    public void StartCountdown()
    {
        // countdown only starts when player activates the grenade
        countdown = delay;
    }


    // Update is called once per frame
    void Update()
    {
        //reduce the countdown by 1 each second
        countdown -= Time.deltaTime;
        if(countdown <= 0f && hasExploded == false) {
            // Grenade explodes
            Explode();
            hasExploded = true;
        }
    }


    public void Explode() {
        //Debug.Log("BOOM!");
        Instantiate(explosionEffect, transform.position, transform.rotation);

        // Explosion impacts object within the sphere zone of the grenade
        Collider[] colliders =  Physics.OverlapSphere(transform.position, blastRadius);

        // loops through each nearby object with a collider
        foreach (Collider nearbyObject in colliders) {

        Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();

        if(rb != null) {
            rb.AddExplosionForce(explosionForce,transform.position, blastRadius);
        }
        
        }

        // Grenade is removed once nearby objects received the explosion force
        Destroy(gameObject);
    }
}
