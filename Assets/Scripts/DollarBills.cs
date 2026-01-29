using UnityEngine;

public class DollarBills : MonoBehaviour
{
    public int target;

    private int hundreds;
    private int fifties;
    private int twenties;
    private int tens;
    private int fives;
    private int ones;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //calculate number of specific bills, and then subtract the counted value
        while (target >= 100)
        {
            target = target - 100;
            hundreds++;
        }

        while (target >= 50)
        {
            target = target - 50;
            fifties++;
        }

        while (target >= 20)
        {
            target = target - 20;
            twenties++;
        }

        while (target >= 10)
        {
            target = target - 10;
            tens++;
        }

        while (target >= 5)
        {
            target = target - 5;
            fives++;
        }

        while (target >= 1)
        {
            target = target - 1;
            ones++;
        }

        //display results in console
        Debug.Log("Dollar Bills Problems: " + hundreds + " Hundreds, " + fifties + " Fifties, " + twenties + " Twenties, " + tens + " Tens, " + fives + " Fives, " + ones + " Ones");
    }
}
