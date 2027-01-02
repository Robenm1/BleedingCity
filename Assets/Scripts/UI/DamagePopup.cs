using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    private const float FloatSpeed = 1.5f;
    private const float FadeStartDelay = 0.4f;
    private const float FadeDuration = 0.4f;
    private TextMeshPro _text, _shadow;
    private float _elapsed;

    private void Awake()
    {
        _text = GetComponent<TextMeshPro>();
        transform.localScale *= 1.22f;

        // Bitmap digits need a separate shadow since they lack SDF outlines.
        var ink = new GameObject("Pixel shadow", typeof(RectTransform), typeof(TextMeshPro));
        ink.transform.SetParent(transform, false);
        ink.transform.localPosition = new Vector3(.028f, -.028f, .01f);
        _shadow = ink.GetComponent<TextMeshPro>();
        _shadow.rectTransform.sizeDelta = _text.rectTransform.sizeDelta;
        _shadow.font = _text.font;
        _shadow.fontSharedMaterial = _text.fontSharedMaterial;
        _shadow.fontSize = _text.fontSize;
        _shadow.alignment = _text.alignment;
        _shadow.color = new Color(.06f, .035f, .08f);
        _shadow.sortingLayerID = _text.sortingLayerID;
        _shadow.sortingOrder = _text.sortingOrder - 1;
    }

    public void Setup(float damage) => Setup(damage, Color.white);

    public void Setup(float damage, Color damageColor)
    {
        damageColor.a = 1f;
        _text.color = damageColor;
        _shadow.alpha = 1f;
        string value = Mathf.RoundToInt(damage).ToString();
        _text.SetText(value);
        _shadow.SetText(value);
        _elapsed = 0f;
    }

    private void LateUpdate()
    {
        var cameraView = Camera.main;
        if (cameraView) transform.rotation = cameraView.transform.rotation;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        transform.position += Vector3.up * FloatSpeed * Time.deltaTime;
        if (_elapsed >= FadeStartDelay)
        {
            float alpha = Mathf.Clamp01(1f - (_elapsed - FadeStartDelay) / FadeDuration);
            _text.alpha = _shadow.alpha = alpha;
        }
        if (_elapsed >= FadeStartDelay + FadeDuration)
            Destroy(gameObject);
    }
}
