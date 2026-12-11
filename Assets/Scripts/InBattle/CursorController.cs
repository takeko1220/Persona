using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public class CursorController : MonoBehaviour
{
    [SerializeField] private TargetSelectManager _targetSelectManager;
    private Dictionary<Transform, Vector3> _initialScales = new Dictionary<Transform, Vector3>();
    private List<GameObject> rootObject = new List<GameObject>();
    private List<GameObject> frontRed = new List<GameObject>();
    private List<GameObject> frontCyan = new List<GameObject>();
    private List<GameObject> backRed = new List<GameObject>();
    private List<GameObject> backCyan = new List<GameObject>();
    private GameObject maskObject;
    [SerializeField] private List<GameObject> movePosition = new List<GameObject>();
    private float _timer = 0;


    private int _positionIndex = 0;
    private bool _isInitialized = false;

    [SerializeField] private GameObject lineImage;
    [SerializeField] private GameObject maskNomalScale;

    [SerializeField] private Transform canvas;

    private void Awake()
    {
        maskObject = transform.Find("Target_Mask").gameObject;
    }

    private void OnEnable()
    {
        if (!_isInitialized) return;


        _timer = 0;

        Transform target = _targetSelectManager.GetCurrentTargetTransform();
        if (target == null) return;

        MoveTo(target);
        ScaleSpeedLine(target);

        maskObject.transform.localPosition = Vector3.zero;

        ResetTargetUiAnim();
        StartEffect();
    }

    private void OnDisable()
    {
        _timer = 0;
    }

    public void Initialize()
    {
        //frontRed frontCyan backRed backCyanの順番でリストに入れた。
        rootObject.Add(transform.Find("UIEffect_front").gameObject);
        rootObject.Add(transform.Find("UIEffect_front_Cyan").gameObject);
        for (int i = 0; i < maskObject.transform.childCount; i++)
        {
            rootObject.Add(maskObject.transform.GetChild(i).gameObject);
        }

        //上のオブジェクトを取得
        for (int i = 0; i < rootObject[0].transform.childCount; i++)
        {
            frontRed.Add(rootObject[0].transform.GetChild(i).gameObject);
        }
        for (int i = 0; i < rootObject[1].transform.childCount; i++)
        {
            frontCyan.Add(rootObject[1].transform.GetChild(i).gameObject);
        }

        //下のオブジェクトを取得
        for (int i = 0; i < rootObject[2].transform.childCount; i++)
        {
            backRed.Add(rootObject[2].transform.GetChild(i).gameObject);
        }
        for (int i = 0; i < rootObject[3].transform.childCount; i++)
        {
            backCyan.Add(rootObject[3].transform.GetChild(i).gameObject);
        }

        //オブジェクトを見えなくする
        foreach (var obj in frontRed)
        {
            obj.gameObject.SetActive(false);
        }
        foreach (var obj in frontCyan)
        {
            obj.gameObject.SetActive(false);
        }
        foreach (var obj in backRed)
        {
            obj.gameObject.SetActive(false);
        }
        foreach (var obj in backCyan)
        {
            obj.gameObject.SetActive(false);
        }
        SaveInitialScales();

        _isInitialized = true;
    }

    private void SaveInitialScales()
    {
        _initialScales.Clear();

        foreach (var obj in frontRed)
        {
            _initialScales[obj.transform] = obj.transform.localScale;
        }

        foreach (var obj in frontCyan)
        {
            _initialScales[obj.transform] = obj.transform.localScale;
        }

        foreach (var obj in backRed)
        {
            _initialScales[obj.transform] = obj.transform.localScale;
        }

        foreach (var obj in backCyan)
        {
            _initialScales[obj.transform] = obj.transform.localScale;
        }
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= 1.2f)
        {
            StartEffect();
            _timer = 0;
        }
    }

    public void StartEffect()
    {
        _positionIndex = Random.Range(0, movePosition.Count);
        maskObject.transform.DOLocalMove(movePosition[_positionIndex].transform.localPosition, 0.2f);
        PlayTargetAnim(frontRed, 3);
        PlayTargetAnim(frontCyan, 3);
        PlayTargetAnim(backRed, 4);
        PlayTargetAnim(backCyan, 4);
    }

    public void PlayTargetAnim(List<GameObject> targets, int randamRange)
    {
        foreach (var obj in targets)
        {
            if (Random.Range(0, randamRange) != 0) continue;

            obj.SetActive(true);

            obj.transform.DOShakeScale(1f, new Vector3(0, 0.02f, 0), 10, 10f, false).OnComplete(() => { obj.SetActive(false); });
        }
    }

    private void ResetTargetUiAnim()
    {
        foreach (var pair in _initialScales)
        {
            Transform target = pair.Key;

            target.DOKill();

            target.localScale = pair.Value;

            target.gameObject.SetActive(false);
        }
    }

    public void MoveTo(Transform target)
    {
        ResetTargetUiAnim();

        Sequence seq = DOTween.Sequence();
        maskObject.transform.localPosition = Vector3.zero;
        seq.Append(transform.DOScale(new Vector3(0.05f, 0.05f, 0f), 0.1f).SetRelative()
            .OnComplete(() => transform.DOScale(new Vector3(-0.05f, -0.05f, 0f), 0.1f).SetRelative().SetDelay(0.5f)));
        seq.Join(maskObject.transform.DOScale(new Vector3(0.06f, 0.06f, 0f), 0.1f).SetRelative()
            .OnComplete(() => maskObject.transform.DOScale(new Vector3(-0.06f, -0.06f, 0f), 0.1f).SetRelative()));

        seq.Append(transform.DOMoveX(target.transform.position.x, 0.2f));
        seq.Join(transform.DOMoveY(target.transform.position.y, 0.2f));
    }

    private void ScaleSpeedLine(Transform target)
    {
        if (target == null) return;

        // インスタンスを生成
        GameObject insObj = Instantiate(lineImage);
        insObj.transform.SetParent(canvas, false);

        RectTransform rectTransform = insObj.GetComponent<RectTransform>();

        // 渡された対象の位置に配置
        Vector2 screenPos = Camera.main.WorldToScreenPoint(target.position);
        rectTransform.position = screenPos;

        rectTransform.localScale = Vector3.one;

        List<GameObject> lineImageTriangle = new List<GameObject>();
        List<GameObject> lineImageTriangleBack = new List<GameObject>();

        // 出した線を取得
        for (int i = 0; i < insObj.transform.childCount; i++)
        {
            lineImageTriangle.Add(insObj.transform.GetChild(i).gameObject);
        }

        for (int i = 0; i < lineImageTriangle.Count; i++)
        {
            lineImageTriangleBack.Add(
                lineImageTriangle[i].transform.GetChild(0).gameObject
            );
        }

        foreach (GameObject obj in lineImageTriangleBack)
        {
            obj.SetActive(false);
        }

        // マスクオブジェクトを小さくする
        maskObject.transform.DOScale(0.01f, 0.4f);

        Sequence masterSequence = DOTween.Sequence();
        masterSequence.SetLink(insObj);

        for (int i = 0; i < lineImageTriangle.Count; i++)
        {
            var sequence = DOTween.Sequence();
            int lineIndex = i;

            RectTransform frontTransform =
                lineImageTriangle[lineIndex].GetComponent<RectTransform>();

            RectTransform rearTransform =
                lineImageTriangleBack[lineIndex].GetComponent<RectTransform>();

            rearTransform.localScale = new Vector3(1f, 0.3f, 1f);

            sequence.Append(
                frontTransform.DOScaleY(4f, 0.3f)
                    .OnComplete(() => lineImageTriangleBack[lineIndex].SetActive(true))
            );

            sequence.Append(frontTransform.DOScaleY(0f, 0.3f));
            sequence.Join(frontTransform.DOScaleX(0f, 0.3f));
            sequence.Join(frontTransform.DOMove(insObj.transform.position, 0.3f));

            sequence.Play();
            masterSequence.Join(sequence);
        }

        // マスクのサイズを元に戻す
        masterSequence.Append(
            maskObject.transform.DOScale(
                maskNomalScale.transform.localScale, 0.4f
            )
        );
    }
}
