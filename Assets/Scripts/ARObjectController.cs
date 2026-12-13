using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARObjectController : MonoBehaviour
{
    [Header("Target AR")]
    public Transform targetObject;      // root prefab = objek ARTrackedImage

    [Header("Rotation")]
    public float rotateStep = 15f;

    [Header("Scale")]
    public float scaleFactor = 1.15f;
    public float minScale = 0.2f;
    public float maxScale = 3.0f;

    [Header("Optional Feedback")]
    public AudioSource audioSource;

    private Transform modelOwner;
    private Vector3 initialScale = Vector3.one;

    void Start()
    {
        FindTargetIfNeeded();
    }

    public void SetTarget(Transform newTarget)
    {
        targetObject = newTarget;
        modelOwner = null;
        Debug.Log("Target Motherboard berhasil dihubungkan!");
    }

    // Target dicari lewat ARTrackedImage (tidak memakai tag)
    public void FindTargetIfNeeded()
    {
        if (targetObject != null) return;

        ARTrackedImage img = FindFirstObjectByType<ARTrackedImage>();
        if (img != null)
            SetTarget(img.transform);
    }

    private bool TargetReady()
    {
        if (targetObject == null)
            FindTargetIfNeeded();

        if (targetObject == null || targetObject.childCount == 0)
        {
            Debug.LogWarning("Target AR belum ditemukan!");
            return false;
        }

        Transform model = GetModel();
        if (modelOwner != model)
        {
            modelOwner = model;
            initialScale = model.localScale;
        }
        return true;
    }

    // Model = child pertama dari root tracking
    private Transform GetModel()
    {
        return targetObject.GetChild(0);
    }

    private Vector3 GetCenter(Transform model)
    {
        Renderer[] rs = model.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return model.position;

        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++)
            b.Encapsulate(rs[i].bounds);

        return b.center;
    }

    // Putar seperti kipas: poros = sumbu atas marker (root.up), titik putar = tengah model
    private void Spin(float angle)
    {
        Transform model = GetModel();
        model.RotateAround(GetCenter(model), targetObject.up, angle);
    }

    public void RotateLeft()
    {
        if (!TargetReady()) return;
        Spin(-rotateStep);
        PlayFeedback();
    }

    public void RotateRight()
    {
        if (!TargetReady()) return;
        Spin(rotateStep);
        PlayFeedback();
    }

    public void ScaleUp()
    {
        if (!TargetReady()) return;
        ApplyScale(scaleFactor);
        PlayFeedback();
    }

    public void ScaleDown()
    {
        if (!TargetReady()) return;
        ApplyScale(1f / scaleFactor);
        PlayFeedback();
    }

    private void ApplyScale(float factor)
    {
        Transform model = GetModel();

        float currentRatio = model.localScale.x / initialScale.x;
        float desiredRatio = Mathf.Clamp(currentRatio * factor, minScale, maxScale);

        model.localScale = initialScale * desiredRatio;
    }

    private void PlayFeedback()
    {
        if (audioSource != null)
            audioSource.Play();
    }
}