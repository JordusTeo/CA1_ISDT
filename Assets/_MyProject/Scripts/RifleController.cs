using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

// the firing logic of the gun

public class RifleController : MonoBehaviour
{
    [Header("Rifle References")]
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable rifleGrabInteractable;

    [SerializeField] private Transform muzzlePoint;

    [Header("Bullet Settings")]
    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private float bulletSpeed = 200f;

    [SerializeField] private float fireCooldown = 0.2f;

    [SerializeField] private float spread;

    [Header("Ammo Settings")]
    [SerializeField] private int magazineSize = 30;

    [SerializeField] private float reloadTime = 2f;

    private int currentAmmo;

    private float nextAllowedFireTime;
    

    /* -- CAMERA SHAKE + MUZZLE FLASH */
    [Header("Graphics and effects")]
    [SerializeField] private GameObject muzzleFlashPrefab;
    [SerializeField] private float muzzleFlashDuration = 0.1f;

    /* -- GUNSHOT AUDIO */
    [Header("Audio settings")]
    [SerializeField] private AudioSource rifleAudioSource;

    [SerializeField] private AudioClip gunshotSound;

    [SerializeField] private float gunshotVolume = 0.8f;

    [SerializeField] private TextMeshProUGUI text;

    /* -- DISPLAYING BULLET COUNT */

    private void Awake()
    {
        // Starts with a full magazine
        currentAmmo = magazineSize;
    }

    public void Update() 
    {
        text.SetText(currentAmmo + " / " + magazineSize);
    }

    private void OnEnable()
    {
        if (rifleGrabInteractable != null)
        {
            rifleGrabInteractable.activated.AddListener(HandleRifleActivated);
        }
    }

    private void OnDisable()
    {
        if (rifleGrabInteractable != null)
        {
            rifleGrabInteractable.activated.RemoveListener(HandleRifleActivated);
        }
    }

    /// <summary>
    /// Called when the player presses the controller Trigger while gripping the rifle.
    /// </summary>
    public void HandleRifleActivated(ActivateEventArgs args)
    {
        FireRifle();
    }

    /// <summary>
    /// Spawns a physics bullet from the muzzle and applies forward velocity.
    /// </summary>
    public void FireRifle()
    {
        if (currentAmmo <= 0)
        {
            Debug.Log("Out of ammo. Reload required.");
            return;
        }

        if (Time.time < nextAllowedFireTime)
        {
            return;
        }

        currentAmmo--;

        nextAllowedFireTime = Time.time + fireCooldown;

        GameObject bullet = Instantiate(
            bulletPrefab,
            muzzlePoint.position,
            muzzlePoint.rotation
        );

        Rigidbody bulletRigidbody = bullet.GetComponent<Rigidbody>();

        if (bulletRigidbody != null)
        {
            bulletRigidbody.linearVelocity = muzzlePoint.forward * bulletSpeed;
        }

        //Spread
        float x  = Random.Range(-spread, spread);
        float y  = Random.Range(-spread, spread);

        Vector3 direction = muzzlePoint.forward + new Vector3(x,y,0);

        /* -- CAMERA SHAKE + MUZZLE FLASH*/
        //camShake.Shake(camshakeMagnitude, camshakeDirection); 

        SpawnMuzzleFlash();

        // Plays gunshot sound when bullet spawns from gun
        PlayGunshotSound();
    }

    private void SpawnMuzzleFlash()
    {
        if (muzzleFlashPrefab == null)
        {
            Debug.LogWarning("Muzzle Flash Prefab has not been assigned.");
            return;
        }

        GameObject muzzleFlash = Instantiate(
            muzzleFlashPrefab,
            muzzlePoint.position,
            muzzlePoint.rotation
        );

        // Parent it to the rifle so it follows the gun briefly while firing.
        muzzleFlash.transform.SetParent(muzzlePoint, true);

        Destroy(muzzleFlash, muzzleFlashDuration);
    }

    private void PlayGunshotSound() 
    {
        if(rifleAudioSource == null || gunshotSound == null)
        {
            Debug.LogWarning("No audio source has been assigned");
            return;
        }
        rifleAudioSource.PlayOneShot(gunshotSound,gunshotVolume);
    }

    /// <summary>
    /// Refills the rifle magazine. Call this from a reload mechanic later.
    /// </summary>
    public void ReloadRifle()
    {
        currentAmmo = magazineSize;
    }
}
