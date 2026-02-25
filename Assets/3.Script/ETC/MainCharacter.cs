using UnityEngine;

public class MainCharacter : MonoBehaviour
{
    private MainCharacterStat stats = new MainCharacterStat();
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        
    }


    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        if (moveX != 0 || moveZ !=0)
        {
            Walk(moveX,moveZ);
        }
    }

    void Walk(float a, float b)
    {
        float moveX = a*stats.Speed*Time.deltaTime;
        float moveZ = b*stats.Speed*Time.deltaTime;

        transform.Translate(moveX, 0, moveZ);


    }

    void Run()
    {

    }

    void Dash()
    {

    }

    void Jump()
    {

    }

    void Attack()
    {

    }

}
