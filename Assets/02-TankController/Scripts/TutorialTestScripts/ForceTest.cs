using System.Collections;
using UnityEngine;

public class ForceTest : MonoBehaviour
{
    private Rigidbody m_rb;
    [SerializeField] private bool ForceTestMethod;
    private bool isUpdateActive;
    [SerializeField] private Vector3 windmillForce;
    private void Awake()
    {
        m_rb = GetComponent<Rigidbody>();
    }
    private void Throw()
    {
        Vector3 force = Random.onUnitSphere * 1000f;
        m_rb.AddForce(force, ForceMode.Impulse);
    }

    private void Windmill()
    {
        isUpdateActive = true;
        StartCoroutine(WindmillUpdate());
    }

    private void Start()
    {
        if (ForceTestMethod)
            Throw();
        else
            Windmill();
    }

    private IEnumerator WindmillUpdate()
    {
        while (isUpdateActive)
        {
            yield return new WaitForFixedUpdate();
            m_rb.AddTorque(windmillForce, ForceMode.Force);
        }
    }
} 
