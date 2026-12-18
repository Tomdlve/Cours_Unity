using UnityEngine;

public enum RoleClass
{
    Guerrier,
    Mage,
    Espion
}

[CreateAssetMenu(fileName = "Role", menuName = "ScriptableObjects/Role", order = 1)]
public class Role : ScriptableObject
{
    public string m_RoleName = "Default";
    public Color m_Color = Color.magenta;

    public Sprite m_RoleIcon;
    public bool m_IsImpostor = false;
    public RoleClass m_Class;
}