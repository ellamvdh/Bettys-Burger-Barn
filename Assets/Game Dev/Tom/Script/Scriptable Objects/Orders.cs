using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Orders", menuName = "Scriptable Objects/Orders")]
public class Orders : ScriptableObject
{
    public List<string> order_Ingredients;

    public GameObject order;
}
