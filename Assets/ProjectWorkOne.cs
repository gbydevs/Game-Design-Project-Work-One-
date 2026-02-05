using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
 // Public variables allow easy adjustment from the Inspector
    public Vector3 moveSpeed = new Vector3(2f, 0f, 0f);   // Translation speed along X-axis
    public Vector3 rotateSpeed = new Vector3(0f, 50f, 0f); // Rotation speed around Y-axis
    public Vector3 scaleSpeed = new Vector3(0.5f, 0.5f, 0.5f); // Scaling speed
    public Vector3 maxScale = new Vector3(5f, 5f, 5f);    // Maximum allowed scale

    void Start()
    {
        Debug.Log("Cube Transformation Started");
    }

    void Update()
    {
        // 1. Translate the cube along the X-axis
        transform.Translate(moveSpeed * Time.deltaTime);

        // 2. Rotate the cube around the Y-axis
        transform.Rotate(rotateSpeed * Time.deltaTime);

        // 3. Gradually scale the cube but do not exceed the maxScale
        Vector3 newScale = transform.localScale + scaleSpeed * Time.deltaTime;
        newScale.x = Mathf.Min(newScale.x, maxScale.x);
        newScale.y = Mathf.Min(newScale.y, maxScale.y);
        newScale.z = Mathf.Min(newScale.z, maxScale.z);
        transform.localScale = newScale;
    }
}
