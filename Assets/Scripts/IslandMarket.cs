using System;
using System.Collections.Generic;
using UnityEngine;

// What an island trades, and for how much. Buying and selling cost the same.
public class IslandMarket : MonoBehaviour
{
    [Serializable]
    public class Offer
    {
        [SerializeField] Item item;
        [Tooltip("Gold for one.")]
        [SerializeField, Min(1)] int price = 1;

        public Item Item => item;
        public int Price => price;
    }

    [SerializeField] List<Offer> offers;

    public IReadOnlyList<Offer> Offers => offers;
}
