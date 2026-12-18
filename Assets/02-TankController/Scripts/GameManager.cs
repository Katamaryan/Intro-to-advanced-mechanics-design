using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject m_tankPrefab;
    [SerializeField] private TankController m_tankRef;
    [SerializeField] private CameraController m_camSpringarm;

    private void Awake()
    {
        m_tankRef.OnAimPerformed += m_camSpringarm.MoveCamera;
        m_tankRef.OnZoomPerformed += m_camSpringarm.ZoomCamera;
        m_camSpringarm.m_target = m_tankRef.transform;
    }
}
