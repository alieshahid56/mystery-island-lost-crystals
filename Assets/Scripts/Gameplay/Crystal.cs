using UnityEngine;

public class Crystal : MonoBehaviour
{
    public int value = 1;
    public float rotateSpeed = 60f;

    [Header("Pickup Juice")]
    [SerializeField] private AudioClip pickupClip;
    [SerializeField][Range(0f, 1f)] private float pickupVolume = 0.8f;
    [SerializeField] private ParticleSystem pickupVfxPrefab;

    private bool collected;

    void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;

        CrystalCollector collector = other.GetComponent<CrystalCollector>();
        if (collector != null)
        {
            collected = true;
            PlayPickupJuice();
            collector.Collect(value);
            Destroy(gameObject);
        }
    }

    private void PlayPickupJuice()
    {
        Vector3 pos = transform.position;

        if (pickupClip != null)
        {
            AudioSource.PlayClipAtPoint(pickupClip, pos, pickupVolume);
        }

        if (pickupVfxPrefab != null)
        {
            ParticleSystem burst = Instantiate(pickupVfxPrefab, pos, Quaternion.identity);
            burst.Play();

            var main = burst.main;
            float lifetime = main.duration + main.startLifetime.constantMax;
            Destroy(burst.gameObject, Mathf.Max(lifetime, 0.5f));
        }
    }
}
