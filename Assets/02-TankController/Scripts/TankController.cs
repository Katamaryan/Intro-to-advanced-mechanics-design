using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class TankController : MonoBehaviour
{
	private AM_02Tank m_ActionMap; //input

	private Rigidbody m_rb;
	[SerializeField] private float m_tankSpeedForward;
	[SerializeField] private float m_tankSpeedReverse;
	private float m_accel;
	[SerializeField] private Transform[] m_wheels;
	private Track[] m_tracks;
	private SuspensionArm[] m_suspensionArms;

	private void Awake()
	{
		m_ActionMap = new AM_02Tank();
		m_rb = GetComponent<Rigidbody>();
		m_tracks = GetComponentsInChildren<Track>();

		for (int i = 0; i < m_wheels.Length; i++)
		{
			if (i < 3)
				m_wheels[i] = transform.GetChild(2).transform.GetChild(i + 1).transform.GetChild(0);
			else
				m_wheels[i] = transform.GetChild(3).transform.GetChild(i - 2).transform.GetChild(0);
        }
    }

	private void Start()
	{
        List<SuspensionArm> SusArms = new List<SuspensionArm>();
        for (int i = 0; i < m_tracks.Length; i++)
        {
            SuspensionArm[] temp = m_tracks[i].m_suspensionArms;
			for (int j = 0; j < temp.Length; j++)
			{
				SusArms.Add(m_tracks[i].m_suspensionArms[j]);
			}
        }

        m_suspensionArms = SusArms.ToArray();
    }

	private void OnEnable()
	{
		m_ActionMap.Enable();

		m_ActionMap.Default.Accelerate.performed += Handle_AcceleratePerformed;
		m_ActionMap.Default.Accelerate.canceled += Handle_AccelerateCanceled;
		m_ActionMap.Default.Steer.performed += Handle_SteerPerformed;
		m_ActionMap.Default.Steer.canceled += Handle_SteerCanceled;
		m_ActionMap.Default.Fire.performed += Handle_FirePerformed;
		m_ActionMap.Default.Fire.canceled += Handle_FireCanceled;
		m_ActionMap.Default.Aim.performed += Handle_AimPerformed;
		m_ActionMap.Default.Zoom.performed += Handle_ZoomPerformed;
	}
	private void OnDisable()
	{
		m_ActionMap.Disable();

		m_ActionMap.Default.Accelerate.performed -= Handle_AcceleratePerformed;
		m_ActionMap.Default.Accelerate.canceled -= Handle_AccelerateCanceled;
		m_ActionMap.Default.Steer.performed -= Handle_SteerPerformed;
		m_ActionMap.Default.Steer.canceled -= Handle_SteerCanceled;
		m_ActionMap.Default.Fire.performed -= Handle_FirePerformed;
		m_ActionMap.Default.Fire.canceled -= Handle_FireCanceled;
		m_ActionMap.Default.Aim.performed -= Handle_AimPerformed;
		m_ActionMap.Default.Zoom.performed -= Handle_ZoomPerformed;
	}

	

	private void Handle_AcceleratePerformed(InputAction.CallbackContext context)
	{
		m_accel = context.ReadValue<float>();
		for (int i = 0; i < m_suspensionArms.Length; i++)
			m_suspensionArms[i].m_wheel.ApplyForce(m_rb, m_accel);
	}

	private void Handle_AccelerateCanceled(InputAction.CallbackContext context)
	{
		m_accel = 0.0f;
		for (int i = 0; i < m_suspensionArms.Length; i++)
			m_suspensionArms[i].m_wheel.BrakeForce();
	}

	private void Handle_SteerPerformed(InputAction.CallbackContext context)
	{
        Debug.Log($"steer performed {context.ReadValue<float>()}");
    }

    private void Handle_SteerCanceled(InputAction.CallbackContext context)
	{
        Debug.Log($"steer canceled {context.ReadValue<float>()}");
    }

    private void Handle_FirePerformed(InputAction.CallbackContext context)
	{
        Debug.Log("fire performed");
    }

    private void Handle_FireCanceled(InputAction.CallbackContext context)
	{
        Debug.Log("fire canceled");
    }

    private void Handle_AimPerformed(InputAction.CallbackContext context)
	{
        Debug.Log($"aim performed {context.ReadValue<Vector2>()}");
    }

    private void Handle_ZoomPerformed(InputAction.CallbackContext context)
	{
        Debug.Log("zoom performed");
    }
}