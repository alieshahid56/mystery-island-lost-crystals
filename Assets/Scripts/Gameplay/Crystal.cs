using UnityEngine;

public class Crystal : MonoBehaviour
{
    public int value = 1;
    public float rotateSpeed = 60f;

    void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        CrystalCollector collector = other.GetComponent<CrystalCollector>();
        if (collector != null)
        {
            collector.Collect(value);
            Destroy(gameObject);
        }
    }
}
