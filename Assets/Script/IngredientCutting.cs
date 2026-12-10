using UnityEngine;
using UnityEngine.InputSystem;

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

    // 包丁の移動速度
    [SerializeField]
    private float knifeSpeed = 3.0f;

    // 切断位置の許容誤差
    [SerializeField]
    private float cutTolerance = 0.1f;

    // 食材の切断処理
    [SerializeField]
    private IngredientSlice ingredientSlice;

    // 切断完了フラグ
    private bool isCut = false;

    // 包丁の移動方向
    private float direction = 1.0f;

    // 目標の切断位置
    private float targetX;

    private void Start()
    {
        CreateCutLine();

        // 包丁の初期位置
        knife.position = new Vector3(
            ingredient.bounds.min.x,
            ingredient.bounds.center.y,
            knife.position.z
        );
    }

    private void Update()
    {
        if (isCut)
        {
            return;
        }

        // 左クリックで切断判定を行う
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            CutIngredient();
        }

        if (!isCut)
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

        // 点線の数を取得する
        int dashCount = cutLine.childCount;

        if (dashCount == 0)
        {
            return;
        }

        // 食材の高さに合わせて点線を配置する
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

    // 切断の成功・失敗を判定する
    // 切断の成功・失敗を判定する
    // 切断の成功・失敗を判定する
    private void CutIngredient()
    {
        Bounds knifeBounds =
            knife.GetComponent<SpriteRenderer>().bounds;

        Bounds lineBounds =
            cutLine.GetChild(0)
            .GetComponent<SpriteRenderer>().bounds;

        bool isHit =
            knifeBounds.max.x >= lineBounds.min.x - cutTolerance &&
            knifeBounds.min.x <= lineBounds.max.x + cutTolerance;

        if (isHit)
        {
            // 包丁の位置で食材を切断する
            if (ingredientSlice.Slice(knife.position.x))
            {
                Debug.Log("切断成功！");

                // 切断完了
                isCut = true;

                // 点線と包丁を非表示にする
                cutLine.gameObject.SetActive(false);
                knife.gameObject.SetActive(false);
            }
        }
        else
        {
            Debug.Log("切断失敗！");
        }
    }
}