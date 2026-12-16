using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class IngredientCutting : MonoBehaviour
{
    // 食材
    [SerializeField]
    private SpriteRenderer ingredient;

    // 包丁
    [SerializeField]
    private Transform knife;

    // 切断ライン
    [SerializeField]
    private Transform cutLine;

    // 食材の切断処理
    [SerializeField]
    private IngredientSlice ingredientSlice;

    // 包丁の移動速度
    [SerializeField]
    private float knifeSpeed = 3.0f;

    // 満点になる切断位置の許容誤差
    [SerializeField]
    private float cutTolerance = 0.02f;

    // 次の切断までの待機時間
    [SerializeField]
    private float resetDelay = 1.0f;

    // 最大切断回数
    private const int maxCuts = 5;

    // 1回の最大スコア
    private const int maxScorePerCut = 200;

    // 合計スコア
    private int score = 0;

    // 現在の切断回数
    private int cutCount = 0;

    // 包丁の移動方向
    private float direction = 1.0f;

    // 目標の切断位置
    private float targetX;

    // 切断処理中かどうか
    private bool isCut = false;

    // ゲーム終了フラグ
    private bool isFinished = false;

    // 合計スコアの取得
    public int Score => score;

    // 切断回数の取得
    public int CutCount => cutCount;

    // ゲーム終了状態の取得
    public bool IsFinished => isFinished;

    // 全体のロス率
    public float LossRate
    {
        get
        {
            if (cutCount == 0)
            {
                return 0.0f;
            }

            return (1.0f - (float)score /
                (cutCount * maxScorePerCut)) * 100.0f;
        }
    }

    private void Start()
    {
        CreateCutLine();

        knife.position = new Vector3(
            ingredient.bounds.min.x,
            ingredient.bounds.center.y,
            knife.position.z
        );
    }

    private void Update()
    {
        if (isCut || isFinished)
        {
            return;
        }

        // 左クリックで食材を切断する
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            CutIngredient();
        }

        if (!isCut && !isFinished)
        {
            MoveKnife();
        }
    }

    // 包丁を左右に往復させる
    private void MoveKnife()
    {
        Bounds bounds = ingredient.bounds;

        float nextX = knife.position.x
            + knifeSpeed * direction * Time.deltaTime;

        if (nextX >= bounds.max.x)
        {
            nextX = bounds.max.x;
            direction = -1.0f;
        }

        if (nextX <= bounds.min.x)
        {
            nextX = bounds.min.x;
            direction = 1.0f;
        }

        knife.position = new Vector3(
            nextX,
            knife.position.y,
            knife.position.z
        );
    }

    // 切断ラインをランダムに生成する
    private void CreateCutLine()
    {
        Bounds bounds = ingredient.bounds;

        float margin = bounds.size.x * 0.25f;

        targetX = Random.Range(
            bounds.min.x + margin,
            bounds.max.x - margin
        );

        cutLine.position = new Vector3(
            targetX,
            bounds.center.y,
            cutLine.position.z
        );

        int dashCount = cutLine.childCount;

        if (dashCount == 0)
        {
            return;
        }

        float lineHeight = bounds.size.y * 0.8f;
        float spacing = lineHeight / dashCount;

        for (int i = 0; i < dashCount; i++)
        {
            Transform dash = cutLine.GetChild(i);

            float y = lineHeight / 2.0f
                - spacing * (i + 0.5f);

            dash.position = new Vector3(
                targetX,
                bounds.center.y + y,
                cutLine.position.z
            );

            dash.localScale = new Vector3(
                0.5f,
                0.1f,
                1.0f
            );
        }
    }

    // 食材の切断とスコア計算
    private void CutIngredient()
    {
        Bounds bounds = ingredient.bounds;

        // 包丁の実際の切断位置
        float cutX = knife.position.x;

        // 目標位置との距離を計算する
        float difference = Mathf.Abs(cutX - targetX);

        // 最大誤差を計算する
        float maxDifference = Mathf.Max(
            Mathf.Abs(targetX - bounds.min.x),
            Mathf.Abs(targetX - bounds.max.x)
        );

        // 許容誤差を考慮して正確率を計算する
        float accuracy = 1.0f - Mathf.Clamp01(
            Mathf.Max(0.0f, difference - cutTolerance)
            / Mathf.Max(0.0001f,
                maxDifference - cutTolerance)
        );

        // 食材を切断する
        if (!ingredientSlice.Slice(cutX))
        {
            return;
        }

        // 今回のスコアを計算する
        int roundScore = Mathf.RoundToInt(
            accuracy * maxScorePerCut
        );

        // 今回のロス率を計算する
        float roundLossRate =
            (1.0f - (float)roundScore / maxScorePerCut)
            * 100.0f;

        score += roundScore;
        cutCount++;

        // 切断結果を表示する
        Debug.Log($"切断回数：{cutCount}/{maxCuts}");
        Debug.Log($"今回のスコア：{roundScore}/200");
        Debug.Log($"今回のロス率：{roundLossRate:F1}%");
        Debug.Log($"合計スコア：{score}/1000");
        Debug.Log($"平均ロス率：{LossRate:F1}%");

        // 切断完了
        isCut = true;

        knife.gameObject.SetActive(false);
        cutLine.gameObject.SetActive(false);

        // 最大切断回数に到達した場合
        if (cutCount >= maxCuts)
        {
            isFinished = true;

            Debug.Log("食材切断終了！");
            Debug.Log($"最終スコア：{score}/1000");
            Debug.Log($"最終ロス率：{LossRate:F1}%");

            SceneManager.LoadScene("HeatControlScene");

            return;
        }

        // 次の切断を開始する
        StartCoroutine(NextRound());
    }

    // 次の切断を開始する
    private IEnumerator NextRound()
    {
        yield return new WaitForSeconds(resetDelay);

        ingredientSlice.ResetIngredient();

        knife.gameObject.SetActive(true);
        cutLine.gameObject.SetActive(true);

        CreateCutLine();

        isCut = false;
    }
}