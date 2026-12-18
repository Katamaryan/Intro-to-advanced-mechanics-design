using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform m_target;
    private Vector2 m_camAngles;
    [SerializeField] private float m_minXAngleDeg = 10;
    [SerializeField] private float m_maxXAngleDeg = 60;
    [SerializeField] private float m_cameraSensitivity;
    [SerializeField] private Transform m_springArm;
    [SerializeField] private Camera m_camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        float magnitude = Vector3.Distance(transform.position, m_target.position);

        Vector3 Offset = m_target.position;
        Offset.y += 4;

        transform.position = Vector3.Lerp(transform.position, Offset, magnitude * Time.deltaTime);
    }
    public void MoveCamera(Vector2 deltaPos)
    {

        deltaPos.y *= -1;
        deltaPos *= m_cameraSensitivity;

        m_camAngles.x = Mathf.Clamp(m_camAngles.x + deltaPos.y, m_minXAngleDeg, m_maxXAngleDeg);
        m_camAngles.y = Mathf.Repeat(m_camAngles.y + deltaPos.x, 360f);

        m_springArm.rotation = Quaternion.Euler(m_camAngles);
    }
    public void ZoomCamera(float delta)
    {
        m_camera.fieldOfView += delta;
    }
   
}
