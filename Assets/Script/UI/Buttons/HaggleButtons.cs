using UnityEngine;

// Haggle panel buttons: Accept, Haggle, Refuse.
public class HaggleButtons : MonoBehaviour
{
    public void AcceptDeal() { GameManager.Instance.Haggle.Accept(); }
    public void HaggleDeal() { GameManager.Instance.Haggle.Haggle(); }

    public void RefuseDeal()
    {
        Customer customer = GameManager.Instance.Haggle.Customer;
        if (customer != null) new SendAwayCommand(customer).Execute(); // same command as right-clicking
    }
}