using System.Collections;
using TMPro;
using UnityEngine;

public sealed class TroopFeedback : MonoBehaviour
{
    public const float NumberLifetime = 0.55f;
    private const float BarWidth = 0.68f;
    private static Sprite _pixel;
    private SpriteRenderer _body;
    private Color _original;
    private Transform _bar;
    private Transform _fill;
    private Coroutine _flash;
    private int _hitIndex;

    public void Initialize(SpriteRenderer body, Team team)
    {
        _body = body;
        _original = body.color;
        if (_pixel == null)
        {
            Texture2D white = Texture2D.whiteTexture;
            _pixel = Sprite.Create(white, new Rect(0, 0, white.width, white.height), new Vector2(0, 0.5f), white.width);
        }

        Vector3 left = body.bounds.center + Vector3.up * (body.bounds.extents.y + 0.13f) - Vector3.right * (BarWidth / 2f);
        _bar = MakeStrip("Health", left, new Color32(18, 23, 35, 255), 1);
        _bar.localScale = new Vector3(BarWidth, 0.092f, 1);
        _bar.SetParent(transform, true);
        Color color = team == Team.Player ? new Color32(65, 200, 255, 255) : new Color32(255, 83, 74, 255);
        _fill = MakeStrip("Remaining", left + Vector3.right * 0.018f, color, 2);
        _fill.localScale = new Vector3(BarWidth - 0.036f, 0.056f, 1);
        _fill.SetParent(_bar, true);
    }

    private Transform MakeStrip(string label, Vector3 position, Color color, int order)
    {
        var strip = new GameObject(label).AddComponent<SpriteRenderer>();
        strip.gameObject.layer = _body.gameObject.layer;
        strip.transform.position = position;
        strip.sprite = _pixel;
        strip.color = color;
        strip.sortingLayerID = _body.sortingLayerID;
        strip.sortingOrder = _body.sortingOrder + order;
        return strip.transform;
    }

    public void ShowHit(float lost, float fraction)
    {
        Vector3 scale = _fill.localScale;
        scale.x = Mathf.Clamp01(fraction) * (BarWidth - 0.036f) / BarWidth;
        _fill.localScale = scale;
        if (_flash != null)
            StopCoroutine(_flash);
        _flash = StartCoroutine(Flash(fraction <= 0));
        StartCoroutine(FloatNumber(lost));
    }

    private IEnumerator Flash(bool lethal)
    {
        _body.color = Color.white;
        if (lethal)
            _bar.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.075f);
        _body.color = _original;
        if (!lethal)
            yield break;

        for (float t = 0; t < 1; t += Time.deltaTime / 0.22f)
        {
            _body.color = Color.Lerp(_original, Color.clear, t);
            yield return null;
        }
        _body.enabled = false;
    }

    private IEnumerator FloatNumber(float lost)
    {
        var label = new GameObject("Damage", typeof(RectTransform)).AddComponent<TextMeshPro>();
        label.gameObject.layer = _body.gameObject.layer;
        label.transform.SetParent(transform, true);
        label.rectTransform.sizeDelta = new Vector2(2, 0.5f);
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 3.2f;
        label.fontStyle = FontStyles.Bold;
        label.sortingLayerID = _body.sortingLayerID;
        label.sortingOrder = _body.sortingOrder + 3;
        label.text = "-" + lost.ToString("0.##");
        label.color = new Color32(255, 231, 148, 255);
        float offset = _hitIndex++ % 2 == 0 ? -0.12f : 0.12f;
        Vector3 start = _bar.position + new Vector3(BarWidth / 2 + offset, 0.23f, 0);
        for (float t = 0; t < 1; t += Time.deltaTime / NumberLifetime)
        {
            label.transform.position = start + Vector3.up * (0.52f * t);
            label.alpha = Mathf.Clamp01((1 - t) * 2);
            yield return null;
        }
        Destroy(label.gameObject);
    }
}
