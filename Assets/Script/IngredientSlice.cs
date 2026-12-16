using UnityEngine;

public class IngredientSlice : MonoBehaviour
{
    // 食材のSprite Renderer
    [SerializeField]
    private SpriteRenderer ingredient;

    // 食材の初期重量（g）
    [SerializeField]
    private float totalWeight = 70.0f;

    // 切断後の左右の距離
    [SerializeField]
    private float separation = 0.15f;

    // 元の食材画像
    private Sprite originalIngredientSprite;

    private Sprite leftSprite;
    private Sprite rightSprite;

    private bool isSliced = false;

    private void Awake()
    {
        originalIngredientSprite = ingredient.sprite;
    }

    // 食材を切断前の状態に戻す
    public void ResetIngredient()
    {
        // 切断後の食材を削除する
        foreach (Transform child in ingredient.transform)
        {
            if (child.name == "Ingredient_Left" ||
                child.name == "Ingredient_Right")
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        Destroy(leftSprite);
        Destroy(rightSprite);

        leftSprite = null;
        rightSprite = null;

        // 元の食材を再表示する
        ingredient.sprite = originalIngredientSprite;
        ingredient.enabled = true;

        isSliced = false;
    }

    // 指定された位置で食材を切断する
    public bool Slice(float cutX)
    {
        if (isSliced)
        {
            return false;
        }

        Sprite originalSprite = ingredient.sprite;
        Texture2D texture = originalSprite.texture;

        Rect rect = originalSprite.rect;
        float pixelsPerUnit = originalSprite.pixelsPerUnit;

        // ワールド座標を画像内の座標に変換する
        Vector3 localPosition =
            ingredient.transform.InverseTransformPoint(
                new Vector3(
                    cutX,
                    ingredient.transform.position.y,
                    ingredient.transform.position.z
                )
            );

        int cutPixel = Mathf.RoundToInt(
            localPosition.x * pixelsPerUnit
            + originalSprite.pivot.x
        );

        int width = Mathf.RoundToInt(rect.width);
        int height = Mathf.RoundToInt(rect.height);

        if (cutPixel <= 0 || cutPixel >= width)
        {
            return false;
        }

        // 画像のピクセル情報を取得する
        Color[] pixels = texture.GetPixels(
            (int)rect.x,
            (int)rect.y,
            width,
            height
        );

        float leftArea = 0.0f;
        float rightArea = 0.0f;

        // 透明部分を除いて左右の面積を計算する
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float alpha = pixels[y * width + x].a;

                if (x < cutPixel)
                {
                    leftArea += alpha;
                }
                else
                {
                    rightArea += alpha;
                }
            }
        }

        // 食材が存在しない位置での切断を防ぐ
        if (leftArea <= 0 || rightArea <= 0)
        {
            return false;
        }

        // 左側の画像を生成する
        leftSprite = Sprite.Create(
            texture,
            new Rect(
                rect.x,
                rect.y,
                cutPixel,
                height
            ),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit
        );

        // 右側の画像を生成する
        rightSprite = Sprite.Create(
            texture,
            new Rect(
                rect.x + cutPixel,
                rect.y,
                width - cutPixel,
                height
            ),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit
        );

        // 左右の食材の位置を計算する
        float leftX =
            (cutPixel / 2.0f - originalSprite.pivot.x)
            / pixelsPerUnit;

        float rightX =
            ((cutPixel + width) / 2.0f
            - originalSprite.pivot.x)
            / pixelsPerUnit;

        float centerY =
            (height / 2.0f - originalSprite.pivot.y)
            / pixelsPerUnit;

        CreatePiece("Ingredient_Left", leftSprite, leftX,
            centerY, -separation);

        CreatePiece("Ingredient_Right", rightSprite, rightX,
            centerY, separation);

        // 元の食材を非表示にする
        ingredient.enabled = false;

        // 面積の割合から重量を計算する
        float totalArea = leftArea + rightArea;

        float leftWeight = totalWeight * leftArea / totalArea;
        float rightWeight = totalWeight * rightArea / totalArea;

        Debug.Log($"左側の重量：{leftWeight:F1}g");
        Debug.Log($"右側の重量：{rightWeight:F1}g");

        isSliced = true;

        return true;
    }

    // 切断された食材を生成する
    private void CreatePiece(
        string objectName,
        Sprite sprite,
        float localX,
        float localY,
        float offsetX)
    {
        GameObject piece = new GameObject(objectName);

        piece.transform.SetParent(
            ingredient.transform,
            false
        );

        piece.transform.localPosition =
            new Vector3(localX, localY, 0);

        // 左右に分離する
        piece.transform.position +=
            Vector3.right * offsetX;

        SpriteRenderer renderer =
            piece.AddComponent<SpriteRenderer>();

        renderer.sprite = sprite;
        renderer.sharedMaterial = ingredient.sharedMaterial;
        renderer.color = ingredient.color;
        renderer.sortingLayerID = ingredient.sortingLayerID;
        renderer.sortingOrder = ingredient.sortingOrder;
    }

    private void OnDestroy()
    {
        Destroy(leftSprite);
        Destroy(rightSprite);
    }
}