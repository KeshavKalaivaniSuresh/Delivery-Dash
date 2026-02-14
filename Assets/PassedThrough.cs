using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;


public class PassedThrough : MonoBehaviour
{
    [SerializeField] float delay = 1f;
    bool hasPackage;
    [SerializeField] TMP_Text customerText;
    [SerializeField] TMP_Text deliveryText;

    void Start()
    {
        customerText.gameObject.SetActive(false);
        deliveryText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Package") && !hasPackage)
        {
            Debug.Log("Just picked up the delivery by passing through it!!! ");
            hasPackage = true; 
            GetComponent<ParticleSystem>().Play();
            customerText.gameObject.SetActive(false);
            deliveryText.gameObject.SetActive(true);
            Destroy(collision.gameObject, delay);
        }

        if(collision.gameObject.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Just delivered by passing through you!!! ");
            hasPackage = false;
            deliveryText.gameObject.SetActive(false);
            GetComponent<ParticleSystem>().Stop();
            customerText.gameObject.SetActive(true);
            Destroy(collision.gameObject, delay);
        }


    }
}
