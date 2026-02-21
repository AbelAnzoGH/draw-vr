using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{   

    public Material material;

    private void OnTriggerEnter (Collider collider){
        // cambiar el color del pincel
        collider.GetComponnent<Renderer>().material = newMaterial;

        //cambiar la linea al color seleccionado
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
