using UnityEngine;

public static class ResultData
{
    //計算結果を保存するスクリプト
    //Score、廃棄量、誤差の計算を計算するスクリプトが欲しい
    public static int Score { get; set; } 
    public static float Error { get; set; }
    public static float Waste { get; set; }

    //料理ごとによる画像の取得場所がわからない
    public static Sprite CookedDishImage { get; set; }
}