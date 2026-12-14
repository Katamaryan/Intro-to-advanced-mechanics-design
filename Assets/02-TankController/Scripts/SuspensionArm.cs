using System;
using UnityEngine;

public class SuspensionArm : MonoBehaviour
{
    public Wheel m_wheel;
    private void Awake()
    {
        m_wheel = GetComponentInChildren<Wheel>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
