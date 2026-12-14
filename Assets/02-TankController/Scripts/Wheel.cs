using System.Collections;
using UnityEngine;

public class Wheel : MonoBehaviour
{
    [SerializeField] private float m_tankSpeedForward;
    [SerializeField] private float m_tankSpeedReverse;
    private bool m_isActive = false;

    

    public void ApplyForce(Rigidbody rb, float accel)
    {
        if (m_isActive) { return; }
        m_isActive = true;
        StartCoroutine(C_ApplyForce(rb, accel));
    }

    public void BrakeForce()
    {
        m_isActive = false;
    }

    private IEnumerator C_ApplyForce(Rigidbody rb, float accel)
    {
        while (m_isActive)
        {
            yield return new WaitForFixedUpdate();

            Vector3 TankForward = transform.forward;
            float TankSpeed = 0;
            if (accel == 1)
                TankSpeed = m_tankSpeedForward;
            else if (accel == -1)
                TankSpeed = m_tankSpeedReverse;
                rb.AddForceAtPosition(accel * TankSpeed * TankForward, transform.position, ForceMode.Acceleration);

        }
    }
}
