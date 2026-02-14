
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed;
    [SerializeField] float moveSpeed;
    [SerializeField] float boostSpeed;
    [SerializeField] float regularSpeed;
    [SerializeField] TMP_Text boostText;
    float delay = 0.5f;

    void Start()
    {
        steerSpeed = 0.5f;
        moveSpeed = 0.03f;
        boostSpeed = 0.06f;
        regularSpeed = 0.03f;

        boostText.gameObject.SetActive(false);
    }
    void Update()
    {

        if (Keyboard.current.upArrowKey.isPressed)
        {
            transform.Translate(0, moveSpeed, 0);
        }else if (Keyboard.current.downArrowKey.isPressed)
        {
            transform.Translate(0, -moveSpeed, 0);
        }else
        {
            transform.Translate(0, 0, 0);
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Rotate(0, 0, steerSpeed);
        }else if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Rotate(0, 0, -steerSpeed);
        }else
        {
            transform.Rotate(0, 0, 0);
        }

        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Boost"))
        {
            moveSpeed = boostSpeed;
            boostText.gameObject.SetActive(true);
            Destroy(collision.gameObject, delay);
        }
    }

    void OnCollisionEnter2D(Collision2D other) 
    {
        moveSpeed = regularSpeed;
        boostText.gameObject.SetActive(false);
    }
}
