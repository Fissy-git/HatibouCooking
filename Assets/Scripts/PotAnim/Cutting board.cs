using UnityEngine;

public class Cuttingboard : MonoBehaviour
{
    public float speed = 30f; // 1•bŠÔ‚ÉŒX‚­Šp“xi30‚È‚ç2•b‚Å60“x‚É“’Bj
    [SerializeField] private float currentAngle = 0f;

    void Update()
    {
        currentAngle = Mathf.MoveTowards(currentAngle, 60f, speed * Time.deltaTime);

        transform.localEulerAngles = new Vector3(0f, 0f, currentAngle);
    }
}
