using UnityEngine;

public class Unit : MonoBehaviour
{
    //コンストラクタを使った初期化に切り替え？　最初からシーンにオブジェクトがあればいらない？
    private bool _isDown = false;

    private bool _isAttackBoosted = false;
    private bool _hasCharge = false;
    public enum UnitSide
    {
        Player,
        Enemy
    }
    //属性相性をまとめたコレクション
    //物　銃　火　氷　雷　風　念　核　祝　呪　万
    //0 弱点 1 耐性 2 普通 3 無効化 4 反射
    public int[] WeekPoints = new int[11];

    [SerializeField] private UnitSide _side;
    public UnitSide Side => _side;


    [SerializeField] public int _initialId;

    public int unitId { get; private set; }
    public string unitName { get; private set; }
    public int initialLevel { get; private set; }

    public int maxHp { get; private set; }
    public int currentHp { get;private set; }
    public int maxSp { get; private set; }
    public int currentSp { get;private set; }

    public int power { get; private set; }
    public int magic {  get; private set; }
    public int defence {  get; private set; }
    public int speed { get; private set; }
    public int luck { get; private set; }

    public void Initialize(UnitData value)
    {
        InitializeStatus(value);
    }

    private void InitializeStatus(UnitData myStatus)
    {
        if(_initialId == myStatus.unitId)
        {
            unitId = myStatus.unitId;
            unitName = myStatus.unitName;
            initialLevel = myStatus.initialLevel;
            maxHp = myStatus.maxHp;
            maxSp = myStatus.maxSp;
            power = myStatus.power;
            magic = myStatus.magic;
            defence = myStatus.defence;
            speed = myStatus.speed;
            luck = myStatus.luck;

            //将来セーブから今のHPを読み取る
            currentHp = maxHp;
            currentSp = maxSp;
        }
        else
        {
            Debug.LogError("データとオブジェクトのIdが違う");
        }
    }

    public void ReceiveDamage(int damage)
    {
        if (damage <= 0)
        {
            Debug.Log("ダメージが0以下");
            return;
            //ブロックや回避につなげる？
        }

        currentHp = Mathf.Max(0,currentHp - damage);

        if (currentHp <= 0) Die();

        Debug.Log(unitName + ":" + damage + "ダメージ受けた");

    }

    public void Die()
    {
        //戦闘不能時の処理
        Debug.Log(unitName + ":" + "戦闘不能");
    }
}　
