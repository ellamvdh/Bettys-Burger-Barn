using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class cook : Bord
{

    [Header("Product Info")]
    [SerializeField] private string CheckForTag = "burger";
    [SerializeField] private GameObject objectToSpawn;

    [Header("Cook Ui")]
    [SerializeField] private GameObject canvas;
    [SerializeField] private Image fillImage;      
    [SerializeField] private float cookTime = 3f;
    private bool cooking = false;
    

    private float timer;
    protected override void Update()
    {
        if (HoldingObject != null)
        {
            if (HoldingObject.tag == CheckForTag)
            {
                if (cooking == false)
                {
                    cooking = true;
                }
            }
        }
        else
        {
            cooking = false;
            timer = 0;
            fillImage.fillAmount = 0;
            canvas.SetActive(false);
        }

       if (cooking == true)
       {
            CookBurger();

       }
    }

    public override void AddIngredient()
    {
        
    }

    private void CookBurger()
    {
        
        cooking = true;
        if (timer >= cookTime)
        {
            //instance the burger and turn of ui
            Destroy(HoldingObject);
            HoldingObject = Instantiate(objectToSpawn, Snap.transform.position, Snap.transform.rotation);
            cooking = false;
            canvas.SetActive(false);
            return;

        }

        canvas.SetActive(true); 
        timer += Time.deltaTime;
        fillImage.fillAmount = Mathf.Clamp01(timer / cookTime);
    }

    public override void RemoveIngredients(GameObject SnapPoint)
    {
        HoldingObject.transform.parent = SnapPoint.transform;
        HoldingObject.transform.localPosition = Vector3.zero;
        HoldingSomething = false;
    }

    public override void AcceptPlaceDown(GameObject pickedUpItem)
    {
        pickedUpItem.transform.parent = Snap.transform;
        pickedUpItem.transform.localPosition = Vector3.zero;
        HoldingSomething = true;
        HoldingObject = pickedUpItem;
    }

}
