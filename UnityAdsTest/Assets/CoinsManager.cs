using TMPro;
using UnityEngine;

public class CoinsManager : MonoBehaviour
{
   [SerializeField] private TextMeshProUGUI _coinsText;
   private int _coins;
   

   public void SetCoins(int coins)
   {
      _coins += coins;
      UpdateCoinUI();
   }
   private void UpdateCoinUI()
   {
      _coinsText.text = "COINS: " + _coins.ToString();
   }
}
