using System;
using UnityEngine;

public class SuspensionArm : MonoBehaviour
{
    [SerializeField] private float m_suspensionArmLength = 0.5f;
    [SerializeField] private LayerMask m_suspensionLayerMask;

    private bool m_isGrounded;

    public bool IsGrounded { get => m_isGrounded; }

    private float m_raycastHitDist;
    public Wheel m_wheel;

    private void Awake()
    {
        m_wheel = GetComponentInChildren<Wheel>();
    }


    private void FixedUpdate()
    {
        if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit, m_suspensionArmLength, m_suspensionLayerMask))
        {
            //Hit something? This wheel is grounded
            m_raycastHitDist = hit.distance;
            m_isGrounded = true;
        }
        else
        {
            //Not hit something? This wheel is not grounded
            m_raycastHitDist = 0;
            m_isGrounded = false;
        }
    }

    private void OnDrawGizmos()
    {
        //In editor? Get out of here
        if (!Application.isPlaying)
            return;

        //Set colour based on if grounded
        if (IsGrounded)
            Gizmos.color = Color.green;
        else
            Gizmos.color = Color.red;

        //Draw line from origin to dist
        Vector3 endPoint = transform.position + -transform.up * m_raycastHitDist;
        Gizmos.DrawLine(transform.position, endPoint);

        //Draw black line for remainder
        Gizmos.color = Color.black;
        Gizmos.DrawLine(endPoint, endPoint + -transform.up * (m_suspensionArmLength - m_raycastHitDist));
    }
}
