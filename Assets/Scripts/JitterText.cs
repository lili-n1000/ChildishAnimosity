using UnityEngine;

public class JitterText : MonoBehaviour
{
    [SerializeField] private float shakeIntensity = 3f;
    private RectTransform rectTransform;
    private Vector2 startPos;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        startPos = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        Vector2 offset = Random.insideUnitCircle * shakeIntensity;
        rectTransform.anchoredPosition = startPos + offset;
    }

    private void OnDisable()
    {
        rectTransform.anchoredPosition = startPos;
    }
}
