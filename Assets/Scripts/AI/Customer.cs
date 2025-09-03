using UnityEngine;

public class Customer : MonoBehaviour
{
    public string[] products;
    public string product;
    public bool wantsProduct;

    private SpriteRenderer mySpriteRenderer;
    private Color colorWantsProduct = Color.green;

    void Start()
    {
        mySpriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        CustomerWantsProduct();
    }

    //Customer wants product
    private void CustomerWantsProduct()
    {
        if (wantsProduct)
        {
            mySpriteRenderer.color = colorWantsProduct;
        }
    }
}
