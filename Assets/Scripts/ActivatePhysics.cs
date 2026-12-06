using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivatePhysics : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 0.5f);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other == null)
            return;

        Rigidbody rb = other.GetComponent<Rigidbody>();

        if (rb == null)
            return;

        if (other.gameObject.tag == "Obstaculo")
        {
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
        }
    }
}
