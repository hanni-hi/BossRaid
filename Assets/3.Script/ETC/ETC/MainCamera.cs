using UnityEngine;

public class MainCamera : MonoBehaviour
{

    [SerializeField] private Transform Point;

    private void Awake()
    {
        transform.position = Point.transform.position;
        transform.rotation = Quaternion.Euler(30f, Point.rotation.y+ 180f,0f);
    }

}
