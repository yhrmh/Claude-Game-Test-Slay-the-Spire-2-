using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 武器组件 - 处理武器攻击检测
/// 这个SB脚本负责检测武器击中了什么，性能必须优化好
/// </summary>
public class Weapon : MonoBehaviour
{
    [Header("武器属性")]
    [SerializeField] private float baseDamage = 25f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private LayerMask hitLayers = -1; // 默认所有层

    [Header("攻击检测")]
    [SerializeField] private bool useRaycast = false; // 是否使用射线检测（更精确但性能稍差）
    [SerializeField] private bool useOverlap = true;  // 是否使用重叠检测（更流畅但稍不精确）

    [Header("调试")]
    [SerializeField] private bool showAttackRange = true;

    public float BaseDamage => baseDamage;

    // 已击中的目标缓存，避免重复伤害
    private HashSet<Collider> hitTargets = new HashSet<Collider>();
    private bool isAttacking = false;

    /// <summary>
    /// 开始攻击 - 启用碰撞检测
    /// </summary>
    public void StartAttack()
    {
        isAttacking = true;
        hitTargets.Clear();
    }

    /// <summary>
    /// 结束攻击 - 清理状态
    /// </summary>
    public void EndAttack()
    {
        isAttacking = false;
        hitTargets.Clear();
    }

    /// <summary>
    /// 执行攻击检测（每帧调用或在动画事件中调用）
    /// 这个函数性能敏感，别tm在Update里乱用
    /// </summary>
    public void PerformAttackCheck()
    {
        if (!isAttacking) return;

        if (useRaycast)
        {
            PerformRaycastAttack();
        }
        else if (useOverlap)
        {
            PerformOverlapAttack();
        }
    }

    /// <summary>
    /// 射线检测攻击 - 更精确，用于远程武器
    /// </summary>
    private void PerformRaycastAttack()
    {
        Vector3 direction = transform.forward;
        Ray ray = new Ray(transform.position, direction);

        if (Physics.Raycast(ray, out RaycastHit hit, attackRange, hitLayers))
        {
            ProcessHit(hit.collider, hit.point);
        }

        // 调试显示
        if (showAttackRange)
        {
            Debug.DrawRay(transform.position, direction * attackRange, Color.red, 0.1f);
        }
    }

    /// <summary>
    /// 重叠检测攻击 - 更流畅，用于近战武器
    /// </summary>
    private void PerformOverlapAttack()
    {
        // 创建检测形状（可以是球体、胶囊体或盒子）
        Vector3 center = transform.position + transform.forward * attackRange * 0.5f;
        Vector3 halfExtents = new Vector3(0.5f, 0.5f, attackRange * 0.5f);

        Collider[] hits = Physics.OverlapBox(center, halfExtents, transform.rotation, hitLayers);

        foreach (var hit in hits)
        {
            ProcessHit(hit, center);
        }

        // 调试显示
        if (showAttackRange)
        {
            DrawDebugBox(center, halfExtents, transform.rotation, Color.blue);
        }
    }

    /// <summary>
    /// 处理击中目标
    /// </summary>
    private void ProcessHit(Collider hitCollider, Vector3 hitPoint)
    {
        // 避免重复击中同一个目标
        if (hitTargets.Contains(hitCollider)) return;
        hitTargets.Add(hitCollider);

        // 检查是否击中了角色
        CharacterCollision character = hitCollider.GetComponentInParent<CharacterCollision>();
        if (character != null)
        {
            character.OnWeaponHit(this, hitCollider, hitPoint);
        }
        else
        {
            // 击中了其他物体（墙壁、地面等）
            Debug.Log($"击中了非角色物体: {hitCollider.name}");
        }
    }

    /// <summary>
    /// 高级攻击检测 - 使用多个射线进行更精确的检测
    /// 用于需要高精度的武器（如剑的刃部）
    /// </summary>
    public void PerformAdvancedAttackCheck(Vector3[] attackPoints, Vector3 direction)
    {
        if (!isAttacking) return;

        foreach (Vector3 point in attackPoints)
        {
            Ray ray = new Ray(point, direction);
            if (Physics.Raycast(ray, out RaycastHit hit, attackRange, hitLayers))
            {
                ProcessHit(hit.collider, hit.point);
            }

            if (showAttackRange)
            {
                Debug.DrawRay(point, direction * attackRange, Color.magenta, 0.1f);
            }
        }
    }

    /// <summary>
    /// 绘制调试盒子
    /// </summary>
    private void DrawDebugBox(Vector3 center, Vector3 halfExtents, Quaternion rotation, Color color)
    {
        // 计算盒子的8个顶点
        Vector3[] vertices = new Vector3[8];
        vertices[0] = center + rotation * new Vector3(-halfExtents.x, -halfExtents.y, -halfExtents.z);
        vertices[1] = center + rotation * new Vector3(halfExtents.x, -halfExtents.y, -halfExtents.z);
        vertices[2] = center + rotation * new Vector3(halfExtents.x, -halfExtents.y, halfExtents.z);
        vertices[3] = center + rotation * new Vector3(-halfExtents.x, -halfExtents.y, halfExtents.z);
        vertices[4] = center + rotation * new Vector3(-halfExtents.x, halfExtents.y, -halfExtents.z);
        vertices[5] = center + rotation * new Vector3(halfExtents.x, halfExtents.y, -halfExtents.z);
        vertices[6] = center + rotation * new Vector3(halfExtents.x, halfExtents.y, halfExtents.z);
        vertices[7] = center + rotation * new Vector3(-halfExtents.x, halfExtents.y, halfExtents.z);

        // 绘制12条边
        Debug.DrawLine(vertices[0], vertices[1], color);
        Debug.DrawLine(vertices[1], vertices[2], color);
        Debug.DrawLine(vertices[2], vertices[3], color);
        Debug.DrawLine(vertices[3], vertices[0], color);
        Debug.DrawLine(vertices[4], vertices[5], color);
        Debug.DrawLine(vertices[5], vertices[6], color);
        Debug.DrawLine(vertices[6], vertices[7], color);
        Debug.DrawLine(vertices[7], vertices[4], color);
        Debug.DrawLine(vertices[0], vertices[4], color);
        Debug.DrawLine(vertices[1], vertices[5], color);
        Debug.DrawLine(vertices[2], vertices[6], color);
        Debug.DrawLine(vertices[3], vertices[7], color);
    }

    private void OnDrawGizmosSelected()
    {
        if (!showAttackRange) return;

        Gizmos.color = Color.red;
        if (useRaycast)
        {
            Gizmos.DrawRay(transform.position, transform.forward * attackRange);
        }
        else if (useOverlap)
        {
            Vector3 center = transform.position + transform.forward * attackRange * 0.5f;
            Vector3 size = new Vector3(1f, 1f, attackRange);
            Gizmos.DrawWireCube(center, size);
        }
    }
}








