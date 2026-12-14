using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//使用NavMeshAgent需要引用AI包
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{

    // 定义是随感血量值 
    // private和public的区别：
    // public类型的变量，Unity界面可以读取和设置，Unity会锁死此变量类型，
    // private 定义的变量只能代码获取，Unity也可以读取，但不会锁死变量。

    // 定义最大血量值
    private float HP_Max = 100f;
    // 定义当前血量值
    private float HP_Now;

    //定义动画控制器
    public Animator animator;

    // 定义主角的攻击力
    private float ATK = 5f;

    // 定义一个死亡变量，用来判断死亡
    public bool isDeath = false;
    // 定义一个获取agent组件的变量
    public NavMeshAgent agent;
    // 定义目标位置的坐标变量
    public Transform target;
    // 定义一个目标列表
    public Transform[] targetList;

    // 定义是否被攻击，如果被攻击，则跟随主角移动。
    public bool beAttack = false;
    // 定义攻击对象，与主角进行绑定
    public Transform attackPlayer;

    // 定义一个攻击状态
    public bool isAttack = false;

    // 创建一个玩家脚本的游戏物体。
    public HeroController heroScript;

    // 定义血条的变量
    public HPScript hpCanvas;

    // 攻击点位置（在敌人前方一定距离用于生成攻击盒子）和攻击盒子预制体
    // 这两个字段原本写在 EnemyAnimator.cs 里，但因为 EnemyAnimator 组件
    // 没有挂到敌人 prefab 上，AttackHerroEvent 一直报 "no receiver"，
    // 所以把生成攻击盒子的逻辑挪到 EnemyController.DoAttack() 里，
    // 这样不依赖 Animation Event 也能正常生成攻击盒子。
    public Transform Attack1pos;
    public GameObject AttackTriggerBoxPrefab;

    // 攻击盒子生成后存活时间
    public float attackBoxLifeTime = 0.2f;

    // 转向速度（值越大转身越快），Inspector 中可调
    public float rotateSpeed = 10f;

    void Start()
    {
        HP_Now = HP_Max;

        // 设置血条的血量（如果血条脚本已指定）
        if (hpCanvas != null)
        {
            hpCanvas.SetHP(HP_Now, HP_Max);
        }

        //获取动画控制器
        animator = GetComponent<Animator>();

        // 获取自己身上的NavMeshAgent组件
        agent = GetComponent<NavMeshAgent>();

        // 初始化巡逻目标：从 Target List 取第一个未空的 Transform 作为兜底
        target = GetValidPatrolTarget();
    }

    /// <summary>
    /// 从 Target List 里随机取一个有效的 Transform 作为巡逻目标。
    /// 优先排除当前 target，避免敌人在同一个点卡住。
    /// 如果全部为空，返回 null（由调用方决定如何处理）。
    /// </summary>
    private Transform GetValidPatrolTarget()
    {
        if (targetList == null || targetList.Length == 0) return null;

        // 收集所有非空的目标
        List<Transform> validTargets = new List<Transform>();
        for (int i = 0; i < targetList.Length; i++)
        {
            if (targetList[i] != null) validTargets.Add(targetList[i]);
        }

        if (validTargets.Count == 0) return null;

        // 如果只有一个有效目标，只能返回它
        if (validTargets.Count == 1) return validTargets[0];

        // 如果有多个目标，优先排除当前目标，避免到达后反复指向自己导致卡住
        if (validTargets.Contains(target))
        {
            validTargets.Remove(target);
        }

        return validTargets[Random.Range(0, validTargets.Count)];
    }
    void Update()
    {
        //Debug.Log(gameObject.name+"敌人的血量："+HP_Now);
        // 判断如果敌人未死亡，则向目标地点移动。
        if (isDeath == false)
        {
            // 如果主角已死亡/销毁，重置被攻击状态，避免继续访问已销毁的 Transform
            if (beAttack && attackPlayer == null)
            {
                beAttack = false;
                attackPlayer = null;
                agent.stoppingDistance = 0f;
                target = GetValidPatrolTarget();
            }

            if(beAttack == false)
            {
                // 巡逻状态下 target 可能为 null（Target List 全部为空时），
                // 这里兜底从 Target List 重新取一个有效目标
                if (target == null)
                {
                    target = GetValidPatrolTarget();
                }

                // 如果跟离目标位置小于等于1.5f，则切换下一个目标位置
                if (target != null && Vector3.Distance(transform.position, target.position) <= 1.5f)
                {
                    // 随机切换下一个目标
                    target = GetValidPatrolTarget();
                }
            }
            else //如果敌人被攻击
            {
                //设置移动目标为主角位置
                target = attackPlayer;

                // 设置NavMeshAgent的停止距离为1.5f，敌人会在1.5f范围内停止跟随主角
                agent.stoppingDistance = 1.5f;
            }

            // 只有 target 有效时才设置目的地，避免空引用异常
            if (target != null)
            {
                agent.SetDestination(target.position);
            }

            // 设置走路动画
            // agent.velocity.magnitude用来判断人物移动速度大于0.05f，则执行"walk"动画
            if (agent.velocity.magnitude > 0.05f)
            {
                // 设置人物移动
                animator.SetBool("walk", true);
            }
            else
            {
                animator.SetBool("walk", false);
            }
        }

        DoAttack();

    }

    // 定义一个返回攻击力的函数，供EnemyAnimator调用
    public float showATK()
    {
        return ATK;
    }

    // 定义一个伤害、扣血的函数
    public void Hurt(float damage,Transform attacker)
    {
        // 如果敌人已经死亡，不再继续扣血
        if (HP_Now <= 0) return;

        HP_Now = HP_Now - damage;

        // 确保血量不会低于0（防止最后一击伤害溢出时出现负数）
        if (HP_Now < 0)
        {
            HP_Now = 0;
        }

        // 设置血条的血量（如果血条脚本已指定）
        if (hpCanvas != null)
        {
            hpCanvas.SetHP(HP_Now, HP_Max);
        }

        if(HP_Now<=0)
        {
            // 标记敌人已死亡，防止 Update() 继续控制移动和攻击，避免死亡后抽搐
            isDeath = true;
            // 停止 NavMeshAgent，避免死亡动画期间被强制位移
            agent.isStopped = true;

            //调用死亡动画
            animator.SetBool("death",true);

            // 播放死亡音效（使用场景中的 deathValid 物体上的 AudioSource）
            GameObject deathSoundObj = GameObject.Find("deathValid");
            if (deathSoundObj != null)
            {
                AudioSource deathAudio = deathSoundObj.GetComponent<AudioSource>();
                if (deathAudio != null && deathAudio.clip != null)
                {
                    deathAudio.PlayOneShot(deathAudio.clip);
                }
            }

            //销毁敌人
            Destroy(gameObject,2f);

            //敌人死亡（被击杀）后，展示hero身上的魂环3秒
            GameObject hero = GameObject.Find("hero");
            if (hero != null)
            {
                //找到hero身上所有的魂环脚本，让它们各自展示一次
                foreach (huanST huan in hero.GetComponentsInChildren<huanST>(true))
                {
                    Debug.Log("aaa");
                    huan.Show();
                }
            }
        }
    }
    // 判断碰撞
    private void OnTriggerEnter(Collider other)
    {
    // 如果碰撞的是主角的攻击盒子，则设置被攻击状态
        if (other.gameObject.tag == "AttackBox")
        {
        //设置被攻击状态
        beAttack = true;
        }
    }

    // 定义一个攻击函数，在这里执行攻击效果
    public void DoAttack()
    {
        if(isDeath == false)
        {
            if(attackPlayer != null)
            {
                //判断自己和攻击目标的距离
                if(Vector3.Distance(transform.position,attackPlayer.transform.position)<=1.5f)
                {
                    // 判断当前攻击状态
                    if (isAttack == false)
                    {
                        // 攻击开始，自己不再移动
                        agent.SetDestination(attackPlayer.transform.position);
                        agent.isStopped = true;

                        // 播放攻击动画
                        isAttack = true;
                        animator.SetTrigger("attack");

                        // 在攻击点位置生成攻击盒子（不依赖 Animation Event，
                        // 避免没有 EnemyAnimator 组件时 AttackHerroEvent no receiver 报错）
                        SpawnAttackBox();

                        // 1秒后执行攻击动画停止，可以再次执行攻击动画。
                        Invoke("AttackEnd", 1f);
                    }
                    else
                    {
                        // 攻击结束，自己可以继续移动
                        agent.isStopped = false;
                        animator.SetTrigger("attackEnd");


                    }
                    // 设置让自己一直面主角
                    Vector3 dir = attackPlayer.transform.position - transform.position;
                    dir.y = 0;
                    dir.Normalize();
                    // 平滑转向，避免瞬间跳转向造成卡顿
                    Quaternion targetRot = Quaternion.LookRotation(dir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSpeed);
                }
            }
        }
    }

    /// <summary>
    /// 在敌人前方的攻击点生成一个 AttackTriggerBox，用代码方式把原来
    /// EnemyAnimator.AttackHerroEvent 的活全干了，这样不依赖动画事件也能正常生成攻击盒子。
    /// </summary>
    private void SpawnAttackBox()
    {
        // 如果预制体没挂，直接警告并返回，否则生成不出攻击盒子主角自然不会掉血
        if (AttackTriggerBoxPrefab == null)
        {
            Debug.LogWarning("EnemyController: AttackTriggerBoxPrefab 未指定，请在 Inspector 里拖入 AttackTriggerBox 预制体（不是脚本）。", this);
            return;
        }

        // 如果攻击点没挂，用敌人正前方作为兜底，避免因为漏挂 Attack1pos 导致完全不打人
        Vector3 spawnPos;
        Quaternion spawnRot;
        Vector3 spawnScale;
        if (Attack1pos != null)
        {
            spawnPos = Attack1pos.position;
            spawnRot = Attack1pos.rotation;
            spawnScale = Attack1pos.localScale;
        }
        else
        {
            Debug.LogWarning("EnemyController: Attack1pos 未指定，已临时使用敌人正前方生成攻击盒子。请在 Inspector 里拖入 Attack1pos。", this);
            spawnPos = transform.position + transform.forward * 1.0f + transform.up * 0.5f;
            spawnRot = transform.rotation;
            spawnScale = Vector3.one;
        }

        GameObject BOX = Instantiate(AttackTriggerBoxPrefab, spawnPos, spawnRot);
        BOX.transform.localScale = spawnScale;
        AttackTriggerBox boxScript = BOX.GetComponent<AttackTriggerBox>();
        if (boxScript != null)
        {
            boxScript.setAttackInit(false, ATK, transform);
        }
        else
        {
            Debug.LogError("EnemyController: AttackTriggerBoxPrefab 上找不到 AttackTriggerBox 脚本，请检查预制体。", this);
        }
    }
    // 定义一个攻击结束的函数
    public void AttackEnd()
    {
        isAttack = false;
    }
}

