using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public BattleDatabase BattleDatabase { get; private set; }

    [SerializeField] private JsonDataLoader _jsonDataLoader;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        UnitDataDefinition UDD = _jsonDataLoader.LoadJson<UnitDataDefinition>(_jsonDataLoader.unitJson);
        SkillDataDefinition SDD = _jsonDataLoader.LoadJson<SkillDataDefinition>(_jsonDataLoader.skillJson);

        UnitDatabase UDb = new UnitDatabase(UDD);
        SkillDatabase SDb = new SkillDatabase(SDD);


        BattleDatabase BD = new BattleDatabase(UDb,SDb);

        InitializeBattleDatabase(BD);
    }

    public void InitializeBattleDatabase(BattleDatabase database)
    {
        BattleDatabase = database;
    }
}
