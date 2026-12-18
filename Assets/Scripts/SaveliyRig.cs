using UnityEngine;

public class SaveliyRig : MonoBehaviour
{
    public Transform headPivot;
    public MeshFilter headMeshFilter;
    public MeshRenderer headRenderer;
    public Mesh roundedHeadMesh;
    public Mesh minecraftCubeMesh;
    public Material normalSkinMat;
    public Material minecraftHeadMat;
    public GameObject rubblePocket;

    public int rulerHits { get; private set; }
    public bool isMinecraftCube { get; private set; }

    public void HitWithRuler()
    {
        rulerHits++;
        headPivot.localRotation = Quaternion.Euler(18f, 0f, Random.Range(-12f, 12f));
    }

    public void HitWithSledgehammer()
    {
        TransformToMinecraftCube();
    }

    public void TransformToMinecraftCube()
    {
        isMinecraftCube = true;
        if (headMeshFilter != null && minecraftCubeMesh != null)
            headMeshFilter.mesh = minecraftCubeMesh;
        if (headRenderer != null && minecraftHeadMat != null)
            headRenderer.sharedMaterial = minecraftHeadMat;

        headPivot.localScale = Vector3.one * 1.15f;
        headPivot.localRotation = Quaternion.identity;
    }

    public void ResetSaveliy()
    {
        rulerHits = 0;
        isMinecraftCube = false;
        if (headMeshFilter != null && roundedHeadMesh != null)
            headMeshFilter.mesh = roundedHeadMesh;
        if (headRenderer != null && normalSkinMat != null)
            headRenderer.sharedMaterial = normalSkinMat;
        if (rubblePocket != null) rubblePocket.SetActive(true);
    }
}
