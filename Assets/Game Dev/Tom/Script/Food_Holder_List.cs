using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Food_Holder_List : MonoBehaviour
{
    public List<GameObject> ingredients;

    private void Update()
    {
        if(ingredients.Count > 1)
        {

            for(int i=1; i <ingredients.Count; i++)
            {
                GameObject lol = ingredients[i-1].transform.GetChild(0).gameObject;
                ingredients[i].transform.position = lol.transform.position;
                
            }
            
            
        }
    }
}
