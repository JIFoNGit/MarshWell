using UnityEngine.UI;
using UnityEngine;

public class QTE_Icon : MonoBehaviour
{
    [SerializeField] private Sprite[] QTE_icon;
    [SerializeField] private Image QTE_View;

    public void ShowQTE(QTE_Type type)
    {
        QTE_View.enabled = true;
        QTE_View.sprite=QTE_icon[(int)type];
    }

    public void HideQTE()
    {

        QTE_View.enabled = false;
    }

    public void MoveTo(Vector2 position)
    {
        this.transform.position = position;
    }
}
