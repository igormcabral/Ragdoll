using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RagdollController : MonoBehaviour
{
    [SerializeField] private Collider thisCollider;
    [SerializeField] private Rigidbody[] allRigidbodies;
    [SerializeField] private bool isKinematic;
    [SerializeField] private Animator anim;
    private void Start()
    {
        allRigidbodies = GetComponentsInChildren<Rigidbody>();
        anim = GetComponent<Animator>();
        ToggleRagdoll(true);
    }

    private void OnCollisionEnter(Collision col)
    {
        if (!isKinematic && col.gameObject.CompareTag("Killers"))
        {
            ToggleRagdoll(false);
        }
    }

    private void ToggleRagdoll(bool animating)
    {
        isKinematic = !animating;
        thisCollider.enabled = animating;

        foreach (var rb in allRigidbodies)
        {
            rb.isKinematic = animating;
        }

        anim.enabled = animating;
    }
}
