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
    private float knifeSpeed = 2.0f;

    // 切断ラインの更新間隔
    [SerializeField]
    private float lineChangeInterval = 2.0f;

    // 経過時間
    private float elapsedTime = 0.0f;

    // 包丁の移動方向
    private float direction = 1.0f;

    // 目標の切断位置
    private float targetX;

    // 切断済みかどうか
    private bool isCut = false;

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
        if (isCut)
        {
            return;
        }

        MoveKnife();

        // 切断ラインを一定時間ごとに更新する
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= lineChangeInterval)
        {
            elapsedTime = 0.0f;
            CreateCutLine();
        }

        // 左クリックで切断する
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            CutIngredient();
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

        // 食材の端から余裕を持たせる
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

        // 食材の高さに合わせて点線を配置する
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

            dash.localPosition = new Vector3(
                0,
                y,
                0
            );

            dash.localScale = new Vector3(
                0.5f,
                0.1f,
                1.0f
            );
        }
    }

    // 切断処理
    private void CutIngredient()
    {
        isCut = true;

        float difference = Mathf.Abs(
            knife.position.x - targetX
        );

        Debug.Log("切断位置の誤差：" + difference);
    }
}