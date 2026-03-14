using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 角色生命值组件 - 处理伤害计算和生命值管理
/// 这个憨批组件负责计算伤害，别tm把逻辑写在UI里
/// </summary>
public class CharacterHealth : MonoBehaviour
{
    [Header("生命值设置")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("伤害倍率")]
    [SerializeField] private float criticalMultiplier = 1.5f; // 要害伤害倍率

    [Header("事件")]
    public UnityEvent<float> onHealthChanged;
    public UnityEvent<DamageInfo> onDamageTaken;
    public UnityEvent onDeath;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;

    private void Start()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    /// <summary>
    /// 受到伤害
    /// 这个函数必须是线程安全的，网络同步时很重要
    /// </summary>
    public void TakeDamage(float damage, BodyPart hitPart, bool isCritical)
    {
        if (IsDead) return;

        // 计算最终伤害
        float finalDamage = damage;
        if (isCritical)
        {
            finalDamage *= criticalMultiplier;
        }

        // 部位特效伤害（可选）
        finalDamage *= GetBodyPartDamageModifier(hitPart);

        // 应用伤害
        currentHealth = Mathf.Max(0, currentHealth - finalDamage);

        // 创建伤害信息
        DamageInfo damageInfo = new DamageInfo
        {
            damage = finalDamage,
            hitPart = hitPart,
            isCritical = isCritical,
            attacker = null, // 可以后续扩展为记录攻击者
            remainingHealth = currentHealth
        };

        // 触发事件
        onDamageTaken?.Invoke(damageInfo);
        onHealthChanged?.Invoke(currentHealth);

        Debug.Log($"艹！受到 {finalDamage} 点伤害，击中部位: {hitPart}, 剩余生命: {currentHealth}");

        // 检查死亡
        if (IsDead)
        {
            Die();
        }
    }

    /// <summary>
    /// 恢复生命值
    /// </summary>
    public void Heal(float amount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        onHealthChanged?.Invoke(currentHealth);

        Debug.Log($"恢复了 {amount} 点生命值，当前生命: {currentHealth}");
    }

    /// <summary>
    /// 死亡处理
    /// </summary>
    private void Die()
    {
        Debug.Log("艹！角色死亡了！");
        onDeath?.Invoke();

        // 这里可以添加死亡动画、掉落物品等逻辑
        // 但别tm把这些逻辑写在这里，应该用事件驱动
    }

    /// <summary>
    /// 获取部位伤害修正（可选扩展）
    /// 比如腿部受伤会影响移动速度等
    /// </summary>
    private float GetBodyPartDamageModifier(BodyPart part)
    {
        switch (part)
        {
            case BodyPart.Head:
                return 1.2f; // 头部额外伤害
            case BodyPart.Chest:
                return 1.0f; // 胸部标准伤害
            case BodyPart.LeftArm:
            case BodyPart.RightArm:
                return 0.9f; // 手臂伤害稍低
            case BodyPart.LeftLeg:
            case BodyPart.RightLeg:
                return 0.8f; // 腿部伤害更低
            case BodyPart.LeftHand:
            case BodyPart.RightHand:
                return 0.7f; // 手部伤害最低
            case BodyPart.LeftFoot:
            case BodyPart.RightFoot:
                return 0.7f; // 脚部伤害最低
            default:
                return 1.0f;
        }
    }

    /// <summary>
    /// 重置生命值（用于重生等）
    /// </summary>
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        onHealthChanged?.Invoke(currentHealth);
    }
}

/// <summary>
/// 伤害信息结构体
/// 这个SB结构体用来传递伤害相关的数据，别tm用class浪费内存
/// </summary>
public struct DamageInfo
{
    public float damage;
    public BodyPart hitPart;
    public bool isCritical;
    public GameObject attacker;
    public float remainingHealth;
}








