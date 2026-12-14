using UnityEngine;

public class Track : MonoBehaviour
{
    private Wheel[] m_wheels;
    public SuspensionArm[] m_suspensionArms;
    private void Awake()
    {
        m_suspensionArms = GetComponentsInChildren<SuspensionArm>();
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
