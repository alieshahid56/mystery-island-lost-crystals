using UnityEngine;

public class Crystal : MonoBehaviour
{
    public int value = 1;
    public float rotateSpeed = 60f;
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
            collector.Collect(value);
            Destroy(gameObject);
        }
    }
}
