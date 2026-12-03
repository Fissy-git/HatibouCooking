using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeatOrderCookingCheck : MonoBehaviour
{
    //配列　弱火、中火、強火
    private string[] _heatArray = { "弱火", "中火", "強火" };
    //配列の要素番号
    private int _index;
    [SerializeField] private TextMeshProUGUI _heatOrder;
    [SerializeField] private TextMeshProUGUI _heatResult;

    //ボタンを押したら値が変換する　弱火なら0,中火なら1,強火なら2
    private int _heatInt = 0;

    //Checkの結果
    private string _result;

    //Button
    [SerializeField] private Button _LowHeatButton;
    [SerializeField] private Button _MediumHeatButton;
    [SerializeField] private Button _HightHeatButton;

    // _indexをアクセスするプロパティ
    public int Index
    {
        get { return _index; }
        set { _index = value; }
    }

    //_heatIntをアクセスするプロパティ
    public int HeatInt
    {
        get { return _heatInt; }
        set { _heatInt = value; }
    }

    //_resultをアクセスするプロパティ
    public string Result
    {
        get { return _result; }
        set { _result = value; }
    }

    private void Awake()
    {
        _RandomHeat();
        _OrderHeat();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _LowHeatButton.onClick.AddListener(_LowHeatButtonClicked);
        _MediumHeatButton.onClick.AddListener(_MediumHeatButtonClicked);
        _HightHeatButton.onClick.AddListener(_HighHeatButtonClicked);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnDestroy()
    {
        _OnDisable();
    }

    //　HeatOrder
    private void _RandomHeat()
    {
        _index = Random.Range(0, _heatArray.Length);
        Debug.Log($"_indexは{_index}");
    }

    private void _OrderHeat()
    {
        _heatOrder.text = ($"{_heatArray[_index]}にしよう");
    }

    //　Cooking
    private void _LowHeat()
    {
        _heatInt = 0;
        Debug.Log($"_heatInt {_heatInt} 弱火にした");
    }

    private void _MediumHeat()
    {
        _heatInt = 1;
        Debug.Log($"_heatInt {_heatInt} 中火にした");
    }

    private void _HighHeat()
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

    private void _LowHeatButtonClicked()
    {
        _LowHeat();
        _result = Checking();
        Debug.Log(_result);
        _heatResult.text = _result;
    }

    private void _MediumHeatButtonClicked()
    {
        _MediumHeat();
        _result = Checking();
        Debug.Log(_result);
        _heatResult.text = _result;
    }

    private void _HighHeatButtonClicked()
    {
        _HighHeat();
        _result = Checking();
        Debug.Log(_result);
        _heatResult.text = _result;
    }

    private void _OnDisable()
    {
        _LowHeatButton.onClick.RemoveListener(_LowHeatButtonClicked);
        _MediumHeatButton.onClick.RemoveListener(_MediumHeatButtonClicked);
        _HightHeatButton.onClick.RemoveListener(_HighHeatButtonClicked);
    }
}
