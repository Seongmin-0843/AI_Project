using System.Collections.Generic;
using UnityEngine;

// 서류함에 넣은 서류를 한 장씩 쌓아 보여 준다. 서류함(부모)의 BoxCollider 바닥 기준.
[RequireComponent(typeof(BoxCollider))]
public class TrayStack : MonoBehaviour
{
    public Material paper;
    [Tooltip("서류함 바닥 두께 (m). 종이가 바닥에 묻히거나 떠 보이면 조정")]
    public float floorOffset = 0.01f;
    [Tooltip("종이 한 장 두께 (m)")]
    public float thickness = 0.004f;

    readonly List<GameObject> sheets = new List<GameObject>();
    // 쌓인 종이의 원래 자리·크기 (서류함 Visual이 마우스를 올려 커질 때 같이 키우려고)
    readonly List<(Transform t, Vector3 pos, Vector3 scale)> rest = new List<(Transform, Vector3, Vector3)>();
    Clickable clickable;

    void Awake() => clickable = GetComponent<Clickable>();

    // 마우스를 올리면 서류함 겉모습(Visual)만 바닥 가운데 기준으로 커져 종이가 바닥·벽에 묻히므로, 종이도 같은 기준·배율로 키운다
    float K => clickable != null ? clickable.HoverFactor : 1f;

    void LateUpdate()
    {
        float k = K;
        foreach (var (t, pos, scale) in rest)
        {
            if (t == null) continue;
            t.position = transform.position + (pos - transform.position) * k;
            t.localScale = scale * k;
        }
    }

    // 지금 커진 상태에서 놓인 종이면 원래(배율 1) 자리·크기로 되돌려 기억
    void Remember(GameObject sheet, float k)
    {
        sheets.Add(sheet);
        var t = sheet.transform;
        rest.Add((t, transform.position + (t.position - transform.position) / k, t.localScale / k));
    }

    public void Add()
    {
        var col = GetComponent<BoxCollider>();
        var ls = transform.lossyScale;
        var size = Vector3.Scale(col.size, ls); // 서류함 실제 크기 (m)
        float w = Mathf.Min(0.21f, size.x * 0.8f), d = Mathf.Min(0.297f, size.z * 0.8f); // A4, 서류함보다 크면 줄임

        var sheet = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sheet.name = "Sheet";
        Destroy(sheet.GetComponent<Collider>()); // 서류함 클릭을 가리지 않게
        sheet.GetComponent<MeshRenderer>().sharedMaterial = paper;
        sheet.transform.SetParent(transform, false);
        sheet.transform.localRotation = Quaternion.Euler(0f, Random.Range(-4f, 4f), 0f);
        sheet.transform.localScale = new Vector3(w / ls.x, thickness / ls.y, d / ls.z);
        float y = col.center.y - col.size.y / 2f + (floorOffset + thickness * (sheets.Count + 0.5f)) / ls.y;
        sheet.transform.localPosition = new Vector3(col.center.x + Random.Range(-0.008f, 0.008f) / ls.x, y, col.center.z + Random.Range(-0.008f, 0.008f) / ls.z);
        Remember(sheet, 1f); // 위 자리·크기는 배율 1 기준
    }

    // 다음 종이가 놓일 자리 (서류함 바닥 가운데 + 쌓인 높이, 월드 좌표. 지금 커진 배율 반영)
    public Vector3 NextTop()
    {
        var col = GetComponent<BoxCollider>();
        float y = col.center.y - col.size.y / 2f + (floorOffset + thickness * sheets.Count) / transform.lossyScale.y;
        var p = transform.TransformPoint(new Vector3(col.center.x, y, col.center.z));
        return transform.position + (p - transform.position) * K; // 마우스를 올려 커진 서류함에 맞춤
    }

    // 가로 w·세로 d(m) 종이가 서류함 안(폭의 80%)에 들어가는 배율 (1 이하)
    public float Fit(float w, float d)
    {
        var size = Vector3.Scale(GetComponent<BoxCollider>().size, transform.lossyScale);
        return Mathf.Min(1f, size.x * 0.8f / w, size.z * 0.8f / d) * K;
    }

    // 도장 연출의 종이를 그대로 쌓는다. 서류함 비율(가로 1.5배 등)에 찌그러지지 않게 부모로 붙이지 않고 자리만 둔다
    public void Keep(GameObject paper) => Remember(paper, K);

    public void Clear()
    {
        foreach (var s in sheets) Destroy(s);
        sheets.Clear();
        rest.Clear();
    }
}
