using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultUI : MonoBehaviour
{
    //保存した結果を画面に表示するスクリプト
    [SerializeField]
    private TMP_Text _scoreText;
    [SerializeField]
    private TMP_Text _errorText;
    [SerializeField] 
    private TMP_Text _wasteText;

    [SerializeField] 
    private Image _dishImage;

    // テスト用の料理画像
    [SerializeField]
    private Sprite _testDishSprite;

    [SerializeField] private Image[] _starImages;

    // 星の画像
    [SerializeField] private Sprite _activeStarSprite;
    [SerializeField] private Sprite _inactiveStarSprite;

    private void Start()
    {
        _scoreText.text = "Score：" + ResultData.Score;
        _errorText.text = "誤差：" + ResultData.Error + "g";
        _wasteText.text = "廃棄：" + ResultData.Waste + "g";

        // テスト用画像をResultDataに保存
        ResultData.CookedDishImage = _testDishSprite;

        // 料理画像を表示
        _dishImage.sprite = ResultData.CookedDishImage;

        // 画像がない場合は非表示
        _dishImage.enabled = ResultData.CookedDishImage != null;

        // 画像の縦横比を維持
        _dishImage.preserveAspect = true;

        // テスト用スコア
        ResultData.Score = 600;

        // 星の表示を更新
        UpdateStars();
    }

    private void UpdateStars()
    {
        // スコア200点ごとに星を1つ増やす
        int starCount = ResultData.Score / 200;

        // 星の数を0～5に制限する
        starCount = Mathf.Clamp(starCount, 0, 5);

        // 星の画像を切り替える
        for (int i = 0; i < _starImages.Length; i++)
        {
            if (i < starCount)
            {
                // 黄色い星
                _starImages[i].sprite = _activeStarSprite;
            }
            else
            {
                // 灰色の星
                _starImages[i].sprite = _inactiveStarSprite;
            }
        }
    }
}