using UnityEngine;

/// <summary>
/// 战斗示例脚本 - 演示如何使用精细碰撞系统
/// 这个憨批脚本只是个示例，别tm直接用在生产代码里
/// </summary>
public class CombatExample : MonoBehaviour
{
    [Header("组件引用")]
    [SerializeField] private Weapon weapon;
    [SerializeField] private Animator animator;

    [Header("攻击设置")]
    [SerializeField] private KeyCode attackKey = KeyCode.Mouse0;
    [SerializeField] private string attackAnimationName = "Attack";

    private bool isAttacking = false;

    private void Update()
    {
        // 检测攻击输入
        if (Input.GetKeyDown(attackKey) && !isAttacking)
        {
            StartAttack();
        }
    }

    /// <summary>
    /// 开始攻击（动画事件或直接调用）
    /// </summary>
    private void StartAttack()
    {
        if (isAttacking) return;

        isAttacking = true;

        // 播放攻击动画
        if (animator != null)
        {
            animator.SetTrigger(attackAnimationName);
        }

        // 通知武器开始攻击
        if (weapon != null)
        {
            weapon.StartAttack();
        }
    }

    /// <summary>
    /// 攻击检测（在动画中间调用）
    /// 这个函数应该在动画的关键帧中调用Animation Event
    /// </summary>
    public void PerformAttackCheck()
    {
        if (weapon != null)
        {
            weapon.PerformAttackCheck();
        }
    }

    /// <summary>
    /// 结束攻击（动画事件）
    /// </summary>
    public void EndAttack()
    {
        isAttacking = false;

        if (weapon != null)
        {
            weapon.EndAttack();
        }
    }

    private void OnDrawGizmos()
    {
        // 显示攻击范围
        if (weapon != null && weapon.transform != null)
        {
            Gizmos.color = Color.red;
            Vector3 center = weapon.transform.position + weapon.transform.forward * 1f;
            Vector3 size = new Vector3(1f, 1f, 2f);
            Gizmos.DrawWireCube(center, size);
        }
    }
}








