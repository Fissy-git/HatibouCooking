using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _scoreText;
    [SerializeField]
    private TMP_Text _errorText;
    [SerializeField] 
    private TMP_Text _wasteText;

    [SerializeField] 
    private Image _dishImage;

    private void Start()
    {
        _scoreText.text = "Score：" + ResultData.Score;
        _errorText.text = "誤差：" + ResultData.Error + "g";
        _wasteText.text = "廃棄：" + ResultData.Waste + "g";

        // 料理画像を表示
        _dishImage.sprite = ResultData.CookedDishImage;

        // 画像がない場合は非表示
        _dishImage.enabled = ResultData.CookedDishImage != null;

        // 画像の縦横比を維持
        _dishImage.preserveAspect = true;
    }
}