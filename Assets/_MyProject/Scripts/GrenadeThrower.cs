using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit;

public class GrenadeThrower : MonoBehaviour
{
    [SerializeField] private float throwForce = 20f;
    [SerializeField] private GameObject grenadePrefab;

    [SerializeField] private Grenade grenadefunc;

    [Header("Grabbing the grenade")]
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable GrenadeGrabInteractable;


    private void OnEnable()
    {
        if (GrenadeGrabInteractable != null)
        {
            GrenadeGrabInteractable.activated.AddListener(HandleGrenadeActivated);
        }
    }

        private void OnDisable()
    {
        if (GrenadeGrabInteractable != null)
        {
            GrenadeGrabInteractable.activated.RemoveListener(HandleGrenadeActivated);
        }
    }

      // Called when the player presses the controller Trigger while gripping the grenade.
      public void HandleGrenadeActivated(ActivateEventArgs args)
    {
        ThrowGrenade();
        // Start the grenade's countdown when the player activates the grenade instead of start
        // start();
    }

    public void ThrowGrenade() {
        GameObject grenade = Instantiate(grenadePrefab, transform.position, transform.rotation);
        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        if(rb !=null) {
        rb.AddForce(transform.forward * throwForce, ForceMode.VelocityChange);
        };
        grenadefunc.StartCountdown();

    }


}

