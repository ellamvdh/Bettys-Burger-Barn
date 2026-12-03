using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Bord : MonoBehaviour, Placeable , Interactable
{
    [Header("Intactable / Placable info")]
    [SerializeField] public GameObject Snap;
    [SerializeField] public bool HoldingSomething = false;
    [SerializeField] public GameObject HoldingObject;
    [SerializeField] public List<string> IngredientsAdded = new List<string>();

    [SerializeField] private GameObject food_Holder;

    private General_Game_Manager game_Manager;

    private void Start()
    {
        game_Manager = General_Game_Manager.Instance;
    }
    public virtual void OnPlace()
    {
        Debug.Log("Bord placed");
    }

    protected virtual void Update()
    {
        
    }
    public GameObject IE_Interact()
    {
        return null;
    }

    public virtual void AddIngredient()
    {
        for (int i = 0; i < IngredientsAdded.Count; i++)
        {
            IngredientsAdded.Remove(IngredientsAdded[i]);
        }
        for (int i = 0; i < game_Manager.current_Food_Holder.GetComponent<Food_Holder_List>().ingredients.Count; i++)
        {
            IngredientsAdded.Add(HoldingObject.GetComponent<Food_Holder_List>().ingredients[i].name);
            //Destroy(HoldingObject);
        }
        Debug.Log("Adding");
    }

    public virtual void RemoveIngredients(GameObject SnapPoint)
    {
        HoldingObject.transform.parent = SnapPoint.transform;
        HoldingObject.transform.localPosition = Vector3.zero;
        HoldingSomething = false;
        for (int i = 0; i < IngredientsAdded.Count; i++)
        {
            IngredientsAdded.Remove(IngredientsAdded[i]);
        }
        Debug.Log("Removing");
    }

    public virtual void AcceptPlaceDown(GameObject pickedUpItem)
    {
        if(game_Manager.current_Food_Holder == null)
        {
            GameObject current_Food_Holder;
            current_Food_Holder = Instantiate(food_Holder, Snap.transform);
            game_Manager.current_Food_Holder = current_Food_Holder;
        }
        else
        {
            game_Manager.current_Food_Holder.transform.parent = Snap.transform;
            game_Manager.current_Food_Holder.transform.localPosition = Vector3.zero;
        }   

        HoldingSomething = true;
        HoldingObject = game_Manager.current_Food_Holder;
        if(pickedUpItem != game_Manager.current_Food_Holder)
        {
            pickedUpItem.transform.parent = game_Manager.current_Food_Holder.transform;
            pickedUpItem.transform.localPosition = Vector3.zero;
            game_Manager.current_Food_Holder.GetComponent<Food_Holder_List>().ingredients.Add(pickedUpItem);
        }
    }
}
