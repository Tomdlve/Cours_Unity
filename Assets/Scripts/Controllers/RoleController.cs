using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoleController : MonoBehaviour
{
    [SerializeField] private Image m_Background;
    [SerializeField] private TextMeshProUGUI m_NameText;
    [SerializeField] private TextMeshProUGUI m_TypeText;

    [Header("New Role Properties")]
    [SerializeField] private Image m_RoleIconImage;
    [SerializeField] private GameObject m_ImpostorBadge;
    [SerializeField] private TextMeshProUGUI m_ClassNameText;
    [SerializeField] private Image m_ClassIconImage;

    [Header("Class Icons")]
    [SerializeField] private Sprite m_GuerrierIcon;
    [SerializeField] private Sprite m_MageIcon;
    [SerializeField] private Sprite m_EspionIcon;

    public void Setup(Role role)
    {
        m_Background.color = role.m_Color;
        m_NameText.text = role.m_RoleName;
        m_TypeText.text = role.m_IsImpostor ? "Imposteur" : "Innocent";

        if (m_RoleIconImage != null)
        {
            m_RoleIconImage.sprite = role.m_RoleIcon;
        }

        if (m_ImpostorBadge != null)
        {
            m_ImpostorBadge.SetActive(role.m_IsImpostor);
        }

        SetupClass(role.m_Class);
    }

    private void SetupClass(RoleClass roleClass)
    {
        string className = "";
        Sprite classIcon = null;

        switch (roleClass)
        {
            case RoleClass.Guerrier:
                className = "Guerrier";
                classIcon = m_GuerrierIcon;
                break;
            case RoleClass.Mage:
                className = "Mage";
                classIcon = m_MageIcon;
                break;
            case RoleClass.Espion:
                className = "Espion";
                classIcon = m_EspionIcon;
                break;
        }

        if (m_ClassNameText != null)
        {
            m_ClassNameText.text = className;
        }

        if (m_ClassIconImage != null)
        {
            m_ClassIconImage.sprite = classIcon;
        }
    }
}
