using UnityEngine;

/// <summary>
/// 身体部位枚举 - 定义所有可击中部位
/// 艹，这个枚举必须和碰撞体的Tag对应上，不然识别不准确
/// </summary>
public enum BodyPart
{
    Head,
    Chest,
    LeftArm,
    RightArm,
    LeftLeg,
    RightLeg,
    LeftHand,
    RightHand,
    LeftFoot,
    RightFoot
}

/// <summary>
/// 身体部位数据 - 存储每个部位的属性
/// 这个SB类用来定义伤害倍率和部位名称
/// </summary>
[System.Serializable]
public class BodyPartData
{
    public BodyPart part;
    public string tagName;           // 碰撞体的Tag
    public float damageMultiplier;   // 伤害倍率（头部通常是2.0，肢体是0.8）
    public bool isCritical;          // 是否为要害部位

    public BodyPartData(BodyPart part, string tag, float multiplier, bool critical = false)
    {
        this.part = part;
        this.tagName = tag;
        this.damageMultiplier = multiplier;
        this.isCritical = critical;
    }
}








