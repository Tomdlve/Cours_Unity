using UnityEngine;

public class RoleManager : MonoBehaviour
{
    [SerializeField]
    private Role[] m_Roles;

    [SerializeField]
    private RoleController m_RolePrefab;

    [SerializeField]
    private Transform m_Root;

    private void Start()
    {
        foreach (Role role in m_Roles)
        {
            RoleController newRole = Instantiate<RoleController>(m_RolePrefab, m_Root);
            newRole.Setup(role);
        }
    }
}
