using UnityEngine;
using UnityEngine.UI;

public class EkranDegistirici : MonoBehaviour
{
    [Header("Где показывать картинку (правое окно Image)")]
    public Image hedefResim;

    [Header("Список картинок для переключения")]
    public Sprite[] resimler;

    // Вызывается кнопкой: передает номер картинки (0, 1, 2, 3...)
    public void ResmiDegistir(int index)
    {
        if (hedefResim == null || resimler == null) return;
        if (index < 0 || index >= resimler.Length) return;

        hedefResim.sprite = resimler[index];
    }
}