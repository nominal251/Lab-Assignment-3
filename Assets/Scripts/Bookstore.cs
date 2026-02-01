using UnityEngine;

public class Bookstore : MonoBehaviour
{
    public float price;
    private float storePrice;

    public int copies;
    
    private float shippingCost;

    private float cost;
    private float grossProfit;
    private float netProfit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        storePrice = price * 0.6f;

        CalculateShipping();

        cost = storePrice * copies + shippingCost;
        grossProfit = price * copies;
        netProfit = grossProfit - cost;

        Debug.Log("Cost: " + cost + ", Gross Profit = " + grossProfit + ", Net Profit = " + netProfit);
    }

    void CalculateShipping()
    {
        if (copies > 1)
        {
            shippingCost = ((copies - 1) * 0.75f) + 3;
        }
        else
        {
            shippingCost = 3f;
        }
    }
}
