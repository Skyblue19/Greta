using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static Vector3 target;

    public float xSpeed = 250.0f;
    public float ySpeed = 120.0f;
    public float zSpeed = 0.05f;
    public float yMinLimit = -20f;
    public float yMaxLimit = 80f;

    public int sensitivityX = 4;
    public int sensitivityY = 4;

    public float minimumX = -360F;
    public float maximumX = 360F;

    public float minimumY = -360F;
    public float maximumY = 360F;

    public float x = SceneManager.xCamera;
    public float y = SceneManager.yCamera;
    public static float z = SceneManager.zCamera;

    public Quaternion originalRotation;

    public void Update()
    {
        // rotation
        if (GretaInput.GetMouseButton(0))
        {
            float xx = GretaInput.MouseX * xSpeed * 0.02f;
            float yy = GretaInput.MouseY * ySpeed * 0.02f;
            if ((xx != 0) || (yy != 0))
            {
                x = Camera.main.transform.eulerAngles.y + xx;
                y = Camera.main.transform.eulerAngles.x - yy;

                Quaternion rotation = Quaternion.Euler(y, x, 0);
                Vector3 position = rotation * new Vector3(0.0f, 0.0f, z) + target;
                Camera.main.transform.rotation = rotation;
                Camera.main.transform.position = position;
            }
        }

        if (GretaInput.GetMouseButton(1))
        {
            Vector3 posi = Camera.main.transform.position;
            Quaternion tmp = Quaternion.Inverse(Camera.main.transform.rotation) * originalRotation;
            posi = tmp * posi;
            target = tmp * target;

            posi.x += GretaInput.MouseX / sensitivityX;
            posi.y -= GretaInput.MouseY / sensitivityX;

            target.x += GretaInput.MouseX / sensitivityX;
            target.y -= GretaInput.MouseY / sensitivityY;

            posi = Quaternion.Inverse(tmp) * posi;
            target = Quaternion.Inverse(tmp) * target;

            Camera.main.transform.position = posi;
        }

        // zoom

        float zMouse = GretaInput.MouseScrollWheel * 1.0F;
        if (zMouse != 0)
        {
            z = z + zMouse;
            Quaternion rot = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, 0);
            Vector3 pos = rot * new Vector3(0.0f, 0.0f, z) + target;
            transform.position = pos;
        }
    }

    public void Awake()
    {
        // Make the rigid body not change rotation
        if (GetComponent<Rigidbody>())
            GetComponent<Rigidbody>().freezeRotation = true;

        // target for rotation
        target = SceneManager.iTarget;

        Vector3 angles = Camera.main.transform.eulerAngles;
        x = angles.y;
        y = angles.x;
        y = ClampAngle(y, yMinLimit, yMaxLimit);

        // init camera
        Quaternion rotation = Quaternion.Euler(y, x, 0);
        Vector3 position = rotation * new Vector3(0.0f, 0.0f, z) + target;

        Camera.main.transform.rotation = rotation;
        Camera.main.transform.position = position;

        originalRotation = Camera.main.transform.rotation = rotation;
    }

    public float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360)
            angle += 360;
        if (angle > 360)
            angle -= 360;
        return Mathf.Clamp(angle, min, max);
    }
}
