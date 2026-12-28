using UnityEngine;

/// <summary>
/// 3D istasyon etiketlerini daima kameraya döndürür ve odak modunda gizler.
/// </summary>
public class BillboardEtiket : MonoBehaviour
{
    public bool odaktaGizle = true;

    Camera _kamera;
    CanvasGroup _canvasGroup;

    void Start()
    {
        _kamera = Camera.main;
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    void LateUpdate()
    {
        if (_kamera == null) _kamera = Camera.main;
        if (_kamera == null) return;

        transform.rotation = _kamera.transform.rotation;

        if (odaktaGizle && _canvasGroup != null && KameraOdak.Ornek != null)
        {
            float hedefAlpha = KameraOdak.Ornek.OdaktaMi ? 0f : 1f;
            _canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, hedefAlpha, Time.deltaTime * 8f);
        }
    }
}
