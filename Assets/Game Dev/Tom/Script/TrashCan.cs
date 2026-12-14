using UnityEngine;

public class TrashCan : Bord
{
    public override void AcceptPlaceDown(GameObject pickedUpItem)
    {
        pickedUpItem.transform.parent = null;
        pickedUpItem.transform.localPosition = Vector3.zero;
        HoldingSomething = false;
        HoldingObject = null;
        General_Game_Manager.Instance.current_Food_Holder = null;
        Destroy(pickedUpItem);
    }

    public override void AddIngredient()
    {

    }

    public override void RemoveIngredients(GameObject SnapPoint)
    {
        
    }
}
