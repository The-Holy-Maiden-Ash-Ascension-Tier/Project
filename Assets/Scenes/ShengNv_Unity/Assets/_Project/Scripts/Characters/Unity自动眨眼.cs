using System.Collections.Generic;
using UnityEngine;
// Define SHENGNV_UNIVRM10 only in projects with the UniVRM 1.0 runtime.
// The ordinary SkinnedMeshRenderer path works without that optional package.
#if SHENGNV_UNIVRM10
using UniVRM10;
#endif

// 将组件挂在角色根节点；按名称寻找每个网格上的闭眼 BlendShape。
[DisallowMultipleComponent]
public sealed class Unity自动眨眼 : MonoBehaviour
{
    [Tooltip("模型中的闭眼形态键名称。当前角色使用 EA_blink。")]
    public string 形态键名称 = "EA_blink";
    [Min(0.1f)] public float 最短间隔 = 2f;
    [Min(0.1f)] public float 最长间隔 = 5f;
    [Min(0.01f)] public float 闭眼时间 = 0.09f;
    [Min(0.01f)] public float 睁眼时间 = 0.15f;
    [Range(0f, 1f)] public float 连续眨眼概率 = 0.12f;
    [Range(0f, 1f)] public float 手动闭眼强度;

    struct Target { public SkinnedMeshRenderer renderer; public int index; }
    readonly List<Target> targets = new List<Target>();
#if SHENGNV_UNIVRM10
    Vrm10Instance vrm;
    ExpressionKey expressionKey;
    bool useVrmExpression;
#endif
    float timer, value;
    int phase;
    bool secondBlink;

    void Awake()
    {
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (r.sharedMesh == null) continue;
            int index = r.sharedMesh.GetBlendShapeIndex(形态键名称);
            if (index >= 0) targets.Add(new Target { renderer = r, index = index });
        }
        if (targets.Count == 0)
        {
            Debug.LogWarning("自动眨眼：没有找到形态键 " + 形态键名称 + "。请检查模型导入设置。", this);
            enabled = false;
            return;
        }
#if SHENGNV_UNIVRM10
        vrm = GetComponent<Vrm10Instance>();
        if (vrm != null && vrm.Vrm != null)
        {
            expressionKey = ExpressionKey.CreateCustom(形态键名称);
            foreach (var key in vrm.Runtime.Expression.ExpressionKeys)
                if (key.Equals(expressionKey)) { useVrmExpression = true; break; }
            if (!useVrmExpression)
            {
                Debug.LogWarning("自动眨眼：VRM 中没有表情 " + 形态键名称 + "，无法安全控制眨眼。", this);
                enabled = false;
                return;
            }
        }
#endif
        Schedule();
    }

    void Schedule()
    {
        float low = Mathf.Max(0.1f, 最短间隔);
        timer = Random.Range(low, Mathf.Max(low, 最长间隔));
        phase = 0;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (phase == 0)
        {
            timer -= dt;
            if (timer <= 0f) { phase = 1; secondBlink = Random.value < 连续眨眼概率; }
        }
        else if (phase == 1)
        {
            value = Mathf.MoveTowards(value, 1f, dt / Mathf.Max(0.01f, 闭眼时间));
            if (value >= 1f) phase = 2;
        }
        else if (phase == 2)
        {
            value = Mathf.MoveTowards(value, 0f, dt / Mathf.Max(0.01f, 睁眼时间));
            if (value <= 0f)
            {
                if (secondBlink) { secondBlink = false; phase = 3; timer = 0.1f; }
                else Schedule();
            }
        }
        else if ((timer -= dt) <= 0f) phase = 1;
#if SHENGNV_UNIVRM10
        if (useVrmExpression)
            vrm.Runtime.Expression.SetWeight(expressionKey, Mathf.Max(value, Mathf.Clamp01(手动闭眼强度)));
#endif
    }

    void LateUpdate()
    {
#if SHENGNV_UNIVRM10
        if (useVrmExpression) return;
#endif
        float weight = Mathf.Max(value, Mathf.Clamp01(手动闭眼强度)) * 100f;
        foreach (var target in targets)
            if (target.renderer != null) target.renderer.SetBlendShapeWeight(target.index, weight);
    }

    void OnDisable()
    {
#if SHENGNV_UNIVRM10
        if (useVrmExpression && vrm != null) vrm.Runtime.Expression.SetWeight(expressionKey, 0f);
        else
#endif
        foreach (var target in targets)
            if (target.renderer != null) target.renderer.SetBlendShapeWeight(target.index, 0f);
        value = 0f;
    }
}
