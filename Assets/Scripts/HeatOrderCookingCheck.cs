using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeatOrderCookingCheck : MonoBehaviour
{
    //配列　弱火、中火、強火
    private string[] _heatArray = { "弱火", "中火", "強火" };
    //ランダムで生成した_heatArrayの要素番号の入れ先
    private string[] _indexArray = new string[3];
    //配列_heatArrayの要素番号
    private int _index;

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

    //リクエストの調理時間
    private float _lowRequestTimeTotal = 0f;
    private float _mediumRequestTimeTotal = 0f;
    private float _highRequestTimeTotal = 0f;

    //Checkの結果
    private string _result;

    //Button
    [SerializeField] private Button _LowHeatButton;
    [SerializeField] private Button _MediumHeatButton;
    [SerializeField] private Button _HightHeatButton;

    //_resultをアクセスするプロパティ
    public string Result
    {
        get { return _result; }
        set { _result = value; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RandomHeat();
        StartCoroutine(OrderHeat());
        _LowHeatButton.onClick.AddListener(LowHeatButtonClicked);
        _MediumHeatButton.onClick.AddListener(MediumHeatButtonClicked);
        _HightHeatButton.onClick.AddListener(HighHeatButtonClicked);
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
            if (_index == 0)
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
            }
        }
        Debug.Log($"_indexArrayの中身は:[0]{_indexArray[0]} [1]{_indexArray[1]} [2]{_indexArray[2]}");
        Debug.Log("_lowRequestTimeTotal合計 " + _lowRequestTimeTotal);
        Debug.Log("_mediumRequestTimeTotal合計 " + _mediumRequestTimeTotal);
        Debug.Log("_highRequestTimeTotal合計 " + _highRequestTimeTotal);
    }
    //　Sceneが始まったら一回リクエストがくる　この後十秒に一回　火加減のリクエストが変わる
    private IEnumerator OrderHeat()
    {
        _heatOrder.text = ($"{_indexArray[0]}にしよう");
        yield return new WaitForSeconds(10f);
        _heatOrder.text = ($"次は{_indexArray[1]}にしよう");
        yield return new WaitForSeconds(10f);
        _heatOrder.text = ($"最後は{_indexArray[2]}にしよう");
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
    public string Checking()
    {
        //OrderとCookingの火加減は同じ、Orderは弱火Cookingは中火、Orderは中火Cookingは弱火　この三つのケースはピッタリと見なす
        if ((_index == _heatInt) || (_index == 0 && _heatInt == 1) || (_index == 1 && _heatInt == 0))
        {
            Debug.Log($"Checking _indexは{_index}");
            return "火加減ピッタリ";
        }
        //上記以外のケースの中でCookingはOrderの火加減はより強い場合は焦げたと見なす
        else if (_index < _heatInt)
        {
            Debug.Log($"Checking _indexは{_index}");
            return "焦げた";
        }
        //そのほか　CookingはOrderの火加減はより弱い場合は火が弱かったと見なす
        else
        {
            Debug.Log($"Checking _indexは{_index}");
            return "火が弱かった";
        }
    }

    /* Button.OnClick.AddListenerの引数は戻り値、引数両方なしのメソッドのみので、もしCookingとCheckingのメソッドに引数を渡すことになったら、
    ここで一旦引数両方なしの中継メソッドを使う */

    private void LowHeatButtonClicked()
    {
        LowHeat();
        CookingTimeCount();
        /* _result = Checking();
        Debug.Log(_result);
        _heatResult.text = _result; */
    }

    private void MediumHeatButtonClicked()
    {
        MediumHeat();
        CookingTimeCount();
        /* _result = Checking();
        Debug.Log(_result);
        _heatResult.text = _result; */
    }

    private void HighHeatButtonClicked()
    {
        HighHeat();
        CookingTimeCount();
       /*  _result = Checking();
        Debug.Log(_result);
        _heatResult.text = _result; */
    }

    private void OnDisable()
    {
        _LowHeatButton.onClick.RemoveListener(LowHeatButtonClicked);
        _MediumHeatButton.onClick.RemoveListener(MediumHeatButtonClicked);
        _HightHeatButton.onClick.RemoveListener(HighHeatButtonClicked);
    }

    private void CookingTimeCount()
    {
        //ボタンが押された回数をカウント
        _hasPressed++;
        //今の時間を取得する
        float now = Time.time;

        if (_hasPressed == 1) //一回目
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
            //一回目がどのボタンを押したかによってdifの保存先が変わる　0 == 弱火, 1 == 中火, 2 == 強火
            if (_firstPressedButton == 0)
            {
                _lowTotalTime += dif;
                Debug.Log("_lowTotalTime:" + _lowTotalTime);
            }
            else if (_firstPressedButton == 1)
            {
                _mediumTotalTime += dif;
                Debug.Log("_mediumTotalTime:" + _mediumTotalTime);
            }
            else if (_firstPressedButton == 2)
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
}
