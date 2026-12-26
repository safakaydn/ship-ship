using UnityEngine;

// Opens while the ship is docked and shows what that island trades.
public class TradeScreen : MonoBehaviour
{
    [SerializeField] ShipDocking ship;
    [SerializeField] ShipCargo cargo;
    [SerializeField] GameObject panel;
    [Tooltip("The rows go in here, one for each item.")]
    [SerializeField] Transform rowList;
    [SerializeField] TradeRow rowPrefab;

    void Update()
    {
        if (ship.IsDocked && !panel.activeSelf)
            Open(ship.DockedAt.GetComponentInParent<IslandMarket>());
        else if (!ship.IsDocked && panel.activeSelf)
            panel.SetActive(false);
    }

    void Open(IslandMarket market)
    {
        foreach (Transform oldRow in rowList)
            Destroy(oldRow.gameObject);

        foreach (IslandMarket.Offer offer in market.Offers)
        {
            TradeRow row = Instantiate(rowPrefab, rowList);
            row.Show(offer, cargo.AmountOf(offer.Item));
        }

        panel.SetActive(true);
    }
}
