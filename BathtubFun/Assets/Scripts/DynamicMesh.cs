using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DynamicMesh : MonoBehaviour
{
    [Min(1)] public int width = 20;
    [Min(1)] public int height = 20;

    public Camera targetCamera;

    [Range(0f, 1f)] public float viewExtension = 0.15f;

    public float maxDistance = 150f;

    public bool autoUpdate = true;

    private Mesh currentMesh;
    private Vector3 lastCamPosition;
    private Quaternion lastCamRotation;

    private const float positionThreshold = 0.02f;
    private const float rotationThreshold = 0.5f;

    private void Start()
    {
        if (currentMesh == null)
        {
            currentMesh = new Mesh();
            currentMesh.MarkDynamic();
        }
        GenerateAndApplyMesh();
    }

    private void Update()
    {
        if (!autoUpdate) return;

        if (targetCamera == null)
            targetCamera = Camera.main;

        Vector3 pos = targetCamera.transform.position;
        Quaternion rot = targetCamera.transform.rotation;

        if (Vector3.Distance(pos, lastCamPosition) > positionThreshold ||
            Quaternion.Angle(rot, lastCamRotation) > rotationThreshold)
        {
            GenerateAndApplyMesh();
        }
    }

    private Vector3 GetGroundIntersection(Vector3 viewportPoint)
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        Ray ray = targetCamera.ViewportPointToRay(viewportPoint);
        Plane groundPlane = new Plane(Vector3.up, 0f);

        // Raycast works from BOTH sides of the plane (above or below)
        if (groundPlane.Raycast(ray, out float enter) && enter > 0.1f)
        {
            Vector3 point = ray.GetPoint(enter);
            if (Vector3.Dot(point - ray.origin, targetCamera.transform.forward) > 0.05f)
            {
                enter = Mathf.Min(enter, maxDistance);
                return ray.GetPoint(enter);
            }
        }

        Vector3 startPos = ray.origin;
        startPos.y = 0f;

        Vector3 dir = ray.direction;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f)
            dir = targetCamera.transform.forward;
        else
            dir = dir.normalized;

        return startPos + dir * maxDistance;
    }

    public Mesh GenerateGridMesh()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        int vertCountX = width + 1;
        int vertCountZ = height + 1;

        Vector3[] vertices = new Vector3[vertCountX * vertCountZ];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[width * height * 6];

        // Extend slightly past the camera view
        float minX = 0f - viewExtension;
        float maxX = 1f + viewExtension;
        float minY = 0f - viewExtension;
        float maxY = 1f + viewExtension;

        Vector3 bl = GetGroundIntersection(new Vector3(minX, minY, 0f));
        Vector3 br = GetGroundIntersection(new Vector3(maxX, minY, 0f));
        Vector3 tl = GetGroundIntersection(new Vector3(minX, maxY, 0f));
        Vector3 tr = GetGroundIntersection(new Vector3(maxX, maxY, 0f));

        int vi = 0;
        for (int z = 0; z < vertCountZ; z++)
        {
            float tZ = (float)z / height;

            Vector3 leftEdge  = Vector3.Lerp(bl, tl, tZ);
            Vector3 rightEdge = Vector3.Lerp(br, tr, tZ);

            for (int x = 0; x < vertCountX; x++)
            {
                float tX = (float)x / width;
                Vector3 pos = Vector3.Lerp(leftEdge, rightEdge, tX);
                pos.y = 0f; // force perfectly flat

                vertices[vi] = pos;
                uvs[vi] = new Vector2(tX, tZ);
                vi++;
            }
        }

        Vector3 center = Vector3.zero;
        for (int i = 0; i < vertices.Length; i++)
            center += vertices[i];
        center /= vertices.Length;
        center.y = 0f;

        for (int i = 0; i < vertices.Length; i++)
            vertices[i] -= center;

        transform.position = center;

        int ti = 0;
        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int v00 = z * vertCountX + x;
                int v10 = v00 + 1;
                int v01 = v00 + vertCountX;
                int v11 = v01 + 1;

                triangles[ti++] = v00;
                triangles[ti++] = v01;
                triangles[ti++] = v10;

                triangles[ti++] = v10;
                triangles[ti++] = v01;
                triangles[ti++] = v11;
            }
        }

        currentMesh.Clear();
        currentMesh.vertices = vertices;
        currentMesh.uv = uvs;
        currentMesh.triangles = triangles;
        currentMesh.RecalculateNormals();
        currentMesh.RecalculateBounds();

        return currentMesh;
    }

    public void GenerateAndApplyMesh()
    {
        Mesh mesh = GenerateGridMesh();
        ApplyToMeshFilter(mesh);

        if (targetCamera != null)
        {
            lastCamPosition = targetCamera.transform.position;
            lastCamRotation = targetCamera.transform.rotation;
        }
    }

    public void ApplyToMeshFilter(Mesh toAssign)
    {
        if (toAssign == null) return;

        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null) mf = gameObject.AddComponent<MeshFilter>();

        mf.sharedMesh = toAssign;
    }

    private void OnValidate()
    {
        if (Application.isPlaying && currentMesh != null)
            GenerateAndApplyMesh();
    }
}