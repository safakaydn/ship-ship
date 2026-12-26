using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One item on the trade screen. Each tap on Buy or Sell trades one.
public class TradeRow : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text priceText;
    [SerializeField] TMP_Text amountText;
    [SerializeField] Button buyButton;
    [SerializeField] Button sellButton;

    IslandMarket.Offer offer;
    ShipCargo cargo;

    public void Show(IslandMarket.Offer offer, ShipCargo cargo)
    {
        this.offer = offer;
        this.cargo = cargo;

        icon.sprite = offer.Item.Icon;
        nameText.text = offer.Item.DisplayName;

        buyButton.onClick.AddListener(() => cargo.Buy(offer.Item, offer.Price));
        sellButton.onClick.AddListener(() => cargo.Sell(offer.Item, offer.Price));

        // A trade in one row can change what the other rows can do, so every row listens.
        cargo.Changed += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (cargo != null)
            cargo.Changed -= Refresh;
    }

    void Refresh()
    {
        priceText.text = offer.Price.ToString();
        amountText.text = cargo.AmountOf(offer.Item).ToString();

        SetUsable(buyButton, cargo.CanBuy(offer.Price));
        SetUsable(sellButton, cargo.CanSell(offer.Item));
    }

    static void SetUsable(Button button, bool usable)
    {
        button.interactable = usable;
        button.GetComponent<CanvasGroup>().alpha = usable ? 1 : 0.35f;
    }
}
