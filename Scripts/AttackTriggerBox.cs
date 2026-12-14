using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackTriggerBox : MonoBehaviour
{
    // 定义一个攻击者变量
    public Transform attackPlayer;

    // 定义一个是否为主角攻击的变量
    public bool IsPlayerAttack = true;

    // 定义伤害值
    public float damage;

    // 防止重复扣血（OnTriggerEnter和主动检测可能同时命中）
    private bool hasDealtDamage = false;

    // 定义一个接收外部传值的默认函数
    public void setAttackInit(bool isPlayer,float dam, Transform attacker = null)
    {
        // 接收外部传入的相关参数：是否为主角和攻击力
        IsPlayerAttack = isPlayer;
        damage = dam;
        attackPlayer = attacker;
    }
    
    void Start()
    {
        // 预制体出现0.2秒后自动销毁
        Destroy(gameObject,0.2f);

        // 主动检测：hero使用CharacterController，它和Trigger Collider之间的
        // OnTriggerEnter在Unity中有已知问题（经常不触发），所以额外用
        // Physics.OverlapBox主动检测一次，确保伤害能正确生效
        StartCoroutine(CheckOverlap());
    }

    void Update()
    {
        
    }

    /// <summary>
    /// 主动检测攻击盒子范围内是否有目标，作为OnTriggerEnter的后备补充。
    /// </summary>
    IEnumerator CheckOverlap()
    {
        // 等一帧让物理引擎稳定
        yield return null;

        if (hasDealtDamage) yield break;

        BoxCollider col = GetComponent<BoxCollider>();
        if (col != null)
        {
            Collider[] hits = Physics.OverlapBox(
                transform.position + transform.TransformVector(col.center),
                Vector3.Scale(col.size, transform.lossyScale) * 0.5f,
                transform.rotation
            );
            foreach (var hit in hits)
            {
                if (hit == col) continue;
                ProcessHit(hit);
                if (hasDealtDamage) break;
            }
        }
    }

    // 设置验证Trigger碰撞的函数
    private void OnTriggerEnter(Collider other)
    {
        ProcessHit(other);
    }

    // 统一处理命中逻辑，OnTriggerEnter和CheckOverlap都会调用此方法
    private void ProcessHit(Collider other)
    {
        if (hasDealtDamage) return;

        if (IsPlayerAttack == true)
        {
            // 如果碰到的是敌人，则扣血
            // 用GetComponent判断而非仅依赖tag，避免敌人未设置Enemy标签导致不掉血
            EnemyController enemyCtrl = other.GetComponent<EnemyController>();
            if (other.gameObject.tag == "Enemy" || enemyCtrl != null)
            {
                if (enemyCtrl == null)
                    enemyCtrl = other.GetComponent<EnemyController>();
                hasDealtDamage = true;
                enemyCtrl.Hurt(damage, attackPlayer);
            }
        }
        else
        {
            // 如果碰到的是主角，则扣血
            // 用GetComponent判断而非仅依赖tag，避免hero未设置Player标签导致不掉血
            HeroController heroCtrl = other.GetComponent<HeroController>();
            if (other.gameObject.tag == "Player" || heroCtrl != null)
            {
                if (heroCtrl == null)
                    heroCtrl = other.GetComponent<HeroController>();
                hasDealtDamage = true;
                heroCtrl.Hurt(damage, attackPlayer);
                Debug.Log("AttackTriggerBox 命中主角，造成 " + damage + " 点伤害。命中对象：" + other.name, this);
            }
        }
    }
}
