using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeatOrderCookingCheck : MonoBehaviour
{
    //配列　弱火、中火、強火
    private string[] _heatArray = { "弱火", "中火", "強火" };
    //配列_heatArrayの要素番号
    private int _index;
    //ランダムで生成した火加減の組み合わせを保存する場所
    private string[] _indexArray = new string[3];


    [SerializeField] private TextMeshProUGUI _startMessegeText;
    [SerializeField] private TextMeshProUGUI _heatOrder;
    //[SerializeField] private TextMeshProUGUI _heatResult;

    //ボタンを押したら値が変換する　弱火なら0,中火なら1,強火なら2
    private int _heatInt = 0;

    //ボタンが押されたのは何回目
    private int _hasPressed = 0;
    //一回目押した時の時間
    private float _firstPressedTime = 0f;
    //一回目押したボタンの_heatIntを保存する 一回目の時押したボタンを記憶する
    private int _firstPressedButton = 0;
    //二回目押したボタンの_heatIntを保存する 二回目の時押したボタンを記憶する
    private int _secondPressedButton = 0;

    //Playerの調理時間
    private float _lowTotalTime = 0f;
    private float _mediumTotalTime = 0f;
    private float _highTotalTime = 0f;
    //その値の合計
    private float _totalTime = 0f;
    //_totalTimeを四捨五入して整数にした値を入れる変数
    private int _totalTimeInt = 0;

    /*
    //リクエストされたそれぞれの火加減の必要時間
    private float _lowRequestTimeTotal = 0f;
    private float _mediumRequestTimeTotal = 0f;
    private float _highRequestTimeTotal = 0f;
    //その値の合計
    private float _requestTimeTotal = 0f;
    */

    //Checkの結果
    private string _result;

    //Button
    [SerializeField] private Button _LowHeatButton;
    [SerializeField] private Button _MediumHeatButton;
    [SerializeField] private Button _HighHeatButton;

    //_resultをアクセスするプロパティ
    public string Result
    {
        get { return _result; }
        set { _result = value; }
    }

    private int _score = 0;

    public int Score
    {
        get { return _score; }
        set { _score = value; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RandomHeat();
        StartCoroutine(TextOverRallProcess());
        _LowHeatButton.onClick.AddListener(LowHeatButtonClicked);
        _MediumHeatButton.onClick.AddListener(MediumHeatButtonClicked);
        _HighHeatButton.onClick.AddListener(HighHeatButtonClicked);
        StartCoroutine(StopCooking());
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnDestroy()
    {
        OnDisable();
    }

    //　HeatOrder 30秒間の火加減をあらかじめに決める _indexArrayに入れる
    private void RandomHeat()
    {
        for (int i = 0; i < _indexArray.Length; i++)
        {
            _index = Random.Range(0, _heatArray.Length);
            _indexArray[i] = _heatArray[_index];
         /* if (_index == 0)
            {
                _lowRequestTimeTotal += 10;
                Debug.Log("_lowRequestTimeTotal now " + _lowRequestTimeTotal);
            } else if (_index == 1)
            {
                _mediumRequestTimeTotal += 10;
                Debug.Log("_mediumRequestTimeTotal now " + _mediumRequestTimeTotal);
            } else
            {
                _highRequestTimeTotal += 10;
                Debug.Log("_highRequestTimeTotal now " + _highRequestTimeTotal);
            } */
        }
     /* Debug.Log($"_indexArrayの中身は:[0]{_indexArray[0]} [1]{_indexArray[1]} [2]{_indexArray[2]}");
        Debug.Log("_lowRequestTimeTotal合計 " + _lowRequestTimeTotal);
        Debug.Log("_mediumRequestTimeTotal合計 " + _mediumRequestTimeTotal);
        Debug.Log("_highRequestTimeTotal合計 " + _highRequestTimeTotal);
        _requestTimeTotal = _lowRequestTimeTotal + _mediumRequestTimeTotal + _highRequestTimeTotal;
        Debug.Log("_requestTimeTotal" + _requestTimeTotal); */
    }
 


    //テキストの表示を司るメソッド
    private IEnumerator TextOverRallProcess()
    { 
        yield return new WaitForSeconds(1f);
        _startMessegeText.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        _startMessegeText.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        OrderHeat1st();
        yield return new WaitForSeconds(10f);
        OrderHeat2nd();
        yield return new WaitForSeconds(10f);
        OrderHeat3rd();
    }

    //リクエストが来たらボタンを表示
    //一回目のリクエスト
    private void OrderHeat1st()
    {
        _heatOrder.text = ($"{_indexArray[0]}にしよう");
        _LowHeatButton.interactable = true;
        _MediumHeatButton.interactable = true;
        _HighHeatButton.interactable = true;
        Debug.Log(1);
    }

    //二回目のリクエスト
    private void OrderHeat2nd()
    {
        _heatOrder.text = ($"次は{_indexArray[1]}にしよう");
        _LowHeatButton.interactable = true;
        _MediumHeatButton.interactable = true;
        _HighHeatButton.interactable = true;
        Debug.Log(2);
    }

    //三回目のリクエスト
    private void OrderHeat3rd()
    {
        _heatOrder.text = ($"最後は{_indexArray[2]}にしよう");
        _LowHeatButton.interactable = true;
        _MediumHeatButton.interactable = true;
        _HighHeatButton.interactable = true;
        Debug.Log(3);
    }


    //　Cooking
    private void LowHeat()
    {
        _heatInt = 0;
        Debug.Log($"_heatInt {_heatInt} 弱火にした");
    }

    private void MediumHeat()
    {
        _heatInt = 1;
        Debug.Log($"_heatInt {_heatInt} 中火にした");
    }

    private void HighHeat()
    {
        _heatInt = 2;
        Debug.Log($"_heatInt {_heatInt} 強火にした");
    }

    //火加減の具合をチェックする　indexはHeatOrder.heatArray[]の要素番号　heatIntはCookingの_heatint、クリックしたボタンによって変わる
    //後でスコアを計算する時のため、一旦返り値を取っておく
    public void Checking()
    {
        //OrderとCookingの火加減は同じ、Orderは弱火Cookingは中火、Orderは中火Cookingは弱火　この三つのケースはピッタリと見なす
        if ((_index == _heatInt) || (_index == 0 && _heatInt == 1) || (_index == 1 && _heatInt == 0))
        {
            _result = "火加減ピッタリ";
        }
        //上記以外のケースの中でCookingはOrderの火加減はより強い場合は焦げたと見なす
        else if (_index < _heatInt)
        {
            _result = "焦げた";
        }
        //そのほか　CookingはOrderの火加減はより弱い場合は火が弱かったと見なす
        else
        {
            _result = "火が弱かった";
        }
    }

    /* Button.OnClick.AddListenerの引数は戻り値、引数両方なしのメソッドのみので、もしCookingとCheckingのメソッドに引数を渡すことになったら、
    ここで一旦引数両方なしの中継メソッドを使う */

    private void LowHeatButtonClicked()
    {
        LowHeat();
        PlayerCookingTimeCount();
        _LowHeatButton.interactable = false;
        _MediumHeatButton.interactable = false;
        _HighHeatButton.interactable = false;
    }

    private void MediumHeatButtonClicked()
    {
        MediumHeat();
        PlayerCookingTimeCount();
        _LowHeatButton.interactable = false;
        _MediumHeatButton.interactable = false;
        _HighHeatButton.interactable = false;
    }

    private void HighHeatButtonClicked()
    {
        HighHeat();
        PlayerCookingTimeCount();
        _LowHeatButton.interactable = false;
        _MediumHeatButton.interactable = false;
        _HighHeatButton.interactable = false;
    }

    private void OnDisable()
    {
        _LowHeatButton.onClick.RemoveListener(LowHeatButtonClicked);
        _MediumHeatButton.onClick.RemoveListener(MediumHeatButtonClicked);
        _HighHeatButton.onClick.RemoveListener(HighHeatButtonClicked);
    }

    private void PlayerCookingTimeCount()
    {
        //ボタンが押された回数をカウント
        _hasPressed++;
        //今の時間を取得する
        float now = Time.time;

        if (_hasPressed == 1) //最初の一回目
        {
            //一回目ボタン押した時の時間を保存
            _firstPressedTime = now;
            //一回目のボタンの_heatInt(どの火加減にしたか)を保存
            _firstPressedButton = _heatInt;
            Debug.Log($"計測開始 _firstPressedButtonは{_firstPressedButton}, _heatIntは{_heatInt}");
        }
        else if (_hasPressed == 2) //二回目
        {
            Debug.Log("二回目が押された");
            //二回目と一回目の差を求める
            float dif = now - _firstPressedTime;
            Debug.Log("dif:" + dif);
            //二回目のボタンの_heatInt(どの火加減にしたか)を保存
            _secondPressedButton = _heatInt;
            Debug.Log("_secondPressedButton:" + _secondPressedButton);
            //一回目がどのボタンを押したかによってdifの保存先が変わる
            //今回リクエストした火加減の組み合わせ（_indexArrayの要素）に含まない火加減をしたら、その火加減の持続時間を計算しない　
            //0 == 弱火, 1 == 中火, 2 == 強火
            if (_firstPressedButton == 0 && _indexArray.Contains("弱火"))
            {
                _lowTotalTime += dif;
                Debug.Log("_lowTotalTime:" + _lowTotalTime);
            }
            else if (_firstPressedButton == 1 && _indexArray.Contains("中火"))
            {
                _mediumTotalTime += dif;
                Debug.Log("_mediumTotalTime:" + _mediumTotalTime);
            }
            else if (_firstPressedButton == 2 && _indexArray.Contains("強火"))
            {
                _highTotalTime += dif;
                Debug.Log("_highTotalTime:" + _highTotalTime);
            }

            //この二回目のボタンを次の周期の一回目のボタンと見なす

            _firstPressedButton = _secondPressedButton;
            _firstPressedTime = now;
            _hasPressed = 1;
        }
    }

    //プレイヤーが調理を始めたら30秒カウントダウンが始まる、0になったら調理終了
    private IEnumerator StopCooking()
    {
        yield return new WaitForSeconds(33f);
        //今の時間を取得
        float now = Time.time;
        //終了前最後押したボタンの時間の差を求める
        float dif = now - _firstPressedTime;
        //その火加減の持続時間を保存する
        if (_firstPressedButton == 0 && _indexArray.Contains("弱火"))
        {
            _lowTotalTime += dif;
            Debug.Log("_lowTotalTime:" + _lowTotalTime);
        }
        else if (_firstPressedButton == 1 && _indexArray.Contains("中火"))
        {
            _mediumTotalTime += dif;
            Debug.Log("_mediumTotalTime:" + _mediumTotalTime);
        }
        else if (_firstPressedButton == 2 && _indexArray.Contains("強火"))
        {
            _highTotalTime += dif;
            Debug.Log("_highTotalTime:" + _highTotalTime);
        }

        _totalTime = _lowTotalTime + _mediumTotalTime + _highTotalTime;
        Debug.Log("有効トータル時間" + _totalTime);
        CalculateScore();
        Debug.Log(_score);
    }

    private void CalculateScore()
    {
        _totalTimeInt = Mathf.RoundToInt(_totalTime);
        if (_totalTimeInt is >= 0 and <= 9)
        {
            _score = 0;
        }
        else if (_totalTimeInt is >= 10 and <= 19)
        {
            _score = 500;
        }
        else if (_totalTimeInt is >= 20 and <= 30)
        {
            _score = 1000;
        }
        else
        {
            Debug.Log($"エラー　想定外の値　_totalTimeInt: {_totalTimeInt},　_totalTime: {_totalTime}");
        }
    }
}
