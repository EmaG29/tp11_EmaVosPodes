using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class cajaCollisionDetection : MonoBehaviour
{
    public TextMeshProUGUI txt_perdiste;
   Vector3 puntoInicial = new Vector3(-0f, 7f, 0f);
   Rigidbody rb;
   float velocidadExtra = 1.1f;
    // Start is called before the first frame update
    void Start()
    {
      int[] posicionesX = {-2, 0, 2};
     transform.position = new Vector3(
        posicionesX[Random.Range(0, 3)],
        puntoInicial.y,
        puntoInicial.z
     );
     rb = GetComponent<Rigidbody>();
     txt_perdiste.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision col){
        Debug.Log("Colision con " + col.gameObject.name);
        if(col.gameObject.CompareTag("Player")){
            Destroy(col.gameObject);
            txt_perdiste.gameObject.SetActive(true);
            
        } else if(col.gameObject.CompareTag("piso")){
          int[] posicionesX = {-2, 0, 2};
          transform.position = new Vector3(
         posicionesX[Random.Range(0, 3)],
         puntoInicial.y,
         puntoInicial.z
         );
         rb.velocity = Vector3.zero;
         rb.angularVelocity = Vector3.zero;
         rb.AddForce(Vector3.down * velocidadExtra, ForceMode.Impulse);
         velocidadExtra += 0.5f;
}
    }
    
}
