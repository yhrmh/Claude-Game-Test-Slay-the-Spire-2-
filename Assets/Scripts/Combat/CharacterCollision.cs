using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 角色碰撞组件 - 管理所有身体部位的碰撞体
/// 这个憨批组件负责识别武器击中了哪个部位，别tm搞混了
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CharacterCollision : MonoBehaviour
{
    [Header("身体部位数据")]
    [SerializeField] private List<BodyPartData> bodyParts = new List<BodyPartData>()
    {
        new BodyPartData(BodyPart.Head, "Head", 2.0f, true),
        new BodyPartData(BodyPart.Chest, "Chest", 1.0f, false),
        new BodyPartData(BodyPart.LeftArm, "LeftArm", 0.7f, false),
        new BodyPartData(BodyPart.RightArm, "RightArm", 0.7f, false),
        new BodyPartData(BodyPart.LeftLeg, "LeftLeg", 0.6f, false),
        new BodyPartData(BodyPart.RightLeg, "RightLeg", 0.6f, false),
        new BodyPartData(BodyPart.LeftHand, "LeftHand", 0.5f, false),
        new BodyPartData(BodyPart.RightHand, "RightHand", 0.5f, false),
        new BodyPartData(BodyPart.LeftFoot, "LeftFoot", 0.5f, false),
        new BodyPartData(BodyPart.RightFoot, "RightFoot", 0.5f, false)
    };

    [Header("调试设置")]
    [SerializeField] private bool showDebugInfo = true;

    private Dictionary<string, BodyPartData> partDictionary;
    private CharacterHealth health;

    private void Awake()
    {
        // 初始化部位字典，提高查找效率
        partDictionary = new Dictionary<string, BodyPartData>();
        foreach (var part in bodyParts)
        {
            partDictionary[part.tagName] = part;
        }

        health = GetComponent<CharacterHealth>();
        if (health == null)
        {
            Debug.LogWarning("艹！CharacterHealth组件没找到，伤害计算会出问题！");
        }
    }

    /// <summary>
    /// 处理碰撞事件 - 当武器击中时调用
    /// 这个函数必须线程安全，别在Update里乱调用
    /// </summary>
    public void OnWeaponHit(Weapon weapon, Collider hitCollider, Vector3 hitPoint)
    {
        string tag = hitCollider.tag;

        if (!partDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"艹！未知的碰撞体Tag: {tag}，检查Tag设置！");
            return;
        }

        BodyPartData hitPart = partDictionary[tag];
        float finalDamage = weapon.BaseDamage * hitPart.damageMultiplier;

        // 调试信息
        if (showDebugInfo)
        {
            Debug.Log($"武器击中部位: {hitPart.part}, Tag: {tag}, 倍率: {hitPart.damageMultiplier}, 最终伤害: {finalDamage}");
            Debug.DrawLine(hitPoint, hitPoint + Vector3.up * 0.5f, hitPart.isCritical ? Color.red : Color.yellow, 2f);
        }

        // 触发伤害事件
        if (health != null)
        {
            health.TakeDamage(finalDamage, hitPart.part, hitPart.isCritical);
        }

        // 触发击中特效
        PlayHitEffect(hitPoint, hitPart.isCritical);
    }

    /// <summary>
    /// 播放击中特效
    /// 要害部位用红色特效，普通部位用黄色
    /// </summary>
    private void PlayHitEffect(Vector3 position, bool isCritical)
    {
        // 这里可以实例化粒子效果或播放音效
        // 暂时用Debug绘制代替
        if (showDebugInfo)
        {
            Color effectColor = isCritical ? Color.red : Color.yellow;
            Debug.DrawLine(position - Vector3.one * 0.1f, position + Vector3.one * 0.1f, effectColor, 1f);
        }
    }

    /// <summary>
    /// 获取指定部位的碰撞体（用于AI瞄准等）
    /// </summary>
    public Collider GetBodyPartCollider(BodyPart part)
    {
        // 遍历所有子碰撞体找到对应Tag的
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            if (partDictionary.ContainsKey(collider.tag) && partDictionary[collider.tag].part == part)
            {
                return collider;
            }
        }
        return null;
    }

    private void OnDrawGizmosSelected()
    {
        if (!showDebugInfo) return;

        // 在编辑器中显示所有部位的碰撞体
        foreach (var part in bodyParts)
        {
            Collider collider = GetBodyPartCollider(part.part);
            if (collider != null)
            {
                Gizmos.color = part.isCritical ? Color.red : Color.green;
                if (collider is BoxCollider box)
                {
                    Gizmos.DrawWireCube(collider.transform.position + box.center, box.size);
                }
                else if (collider is SphereCollider sphere)
                {
                    Gizmos.DrawWireSphere(collider.transform.position + sphere.center, sphere.radius);
                }
                else if (collider is CapsuleCollider capsule)
                {
                    Vector3 center = collider.transform.position + capsule.center;
                    Gizmos.DrawWireSphere(center + Vector3.up * capsule.height * 0.5f, capsule.radius);
                    Gizmos.DrawWireSphere(center + Vector3.down * capsule.height * 0.5f, capsule.radius);
                }
            }
        }
    }
}








