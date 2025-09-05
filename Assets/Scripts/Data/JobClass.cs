using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 전술 게임용 캐릭터 타입들 (TacticalTileGame.Data 네임스페이스)
/// </summary>
namespace TacticalTileGame.Data
{
    /// <summary>
    /// 전술 게임용 캐릭터 클래스 (JobClass와 동일하지만 네임스페이스 호환성을 위해)
    /// </summary>
    public enum JobClass
    {
        None = 0,
        Warrior = 1,
        Knight = 2,
        Mage = 3,
        Priest = 4,
        Rogue = 5,
        Sage = 6,
        Archer = 7,
        Gunner = 8,
        All = 999
    }

    /// <summary>
    /// 전술 게임용 캐릭터 레어도
    /// </summary>
    public enum CharacterRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    [CreateAssetMenu(fileName = "JobData", menuName = "TacticalTileGame/Job Data", order = 0)]
    public class JobData : ScriptableObject
    {
        [Header("직업 정보")]
        public JobClass JobClass;
        public CharacterRarity rarity;
        [TextArea] public string description;

        [Header("능력치 배율")]
        public float hpMultiplier = 1f;
        public float attackMultiplier = 1f;
        public float defenseMultiplier = 1f;
        public float magicMultiplier = 1f;
        public float speedMultiplier = 1f;
        public float criticalBonus = 0f;

        [Header("공격 패턴")]
        public AttackPatternType attackPatternType;
        public List<Vector2Int> customOffsets = new List<Vector2Int>();
        // 패턴 타입이 Custom일 경우 이 리스트 사용
    }

    public enum AttackPatternType
    {
        Adjacent,       // 주변 1칸
        Forward2,       // 전방 2칸
        Area3x3,        // 3x3 광역
        Area2x2,        // 2x2 범위
        Diagonal,       // 대각선
        Cross,          // 십자
        StraightPierce, // 직선 관통
        OppositeBoard,  // 건너편 타일 단일
        Custom          // 사용자 정의 (customOffsets 사용)
    }
} 