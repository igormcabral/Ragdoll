using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinning : MonoBehaviour
{
    [SerializeField] private float spinSpeed;

    private void Update()
    {
        transform.Rotate(0f, spinSpeed, 0f * Time.deltaTime);
    }
}
