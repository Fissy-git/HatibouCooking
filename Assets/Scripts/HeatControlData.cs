using UnityEngine;

public class HeatControlData : MonoBehaviour
{
    public enum HeatResult
    {
        火加減ピッタリ,
        焦げた,
        生焼け
    }

    private HeatResult _perfect = HeatResult.火加減ピッタリ;
    private HeatResult _burned = HeatResult.焦げた;
    private HeatResult _underCooked = HeatResult.生焼け;

    public HeatResult Perfect
    {
        get { return _perfect; }
    }

    public HeatResult Burned
    {
        get { return _burned; }
    }

    public HeatResult UnderCooked
    {
        get { return _underCooked; }
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
