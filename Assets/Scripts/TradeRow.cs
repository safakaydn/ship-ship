using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One item on the trade screen. The Buy and Sell buttons don't work yet.
public class TradeRow : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text priceText;
    [SerializeField] TMP_Text amountText;

    public void Show(IslandMarket.Offer offer, int amountOnShip)
    {
        icon.sprite = offer.Item.Icon;
        nameText.text = offer.Item.DisplayName;
        priceText.text = offer.Price.ToString();
        amountText.text = amountOnShip.ToString();
    }
}
