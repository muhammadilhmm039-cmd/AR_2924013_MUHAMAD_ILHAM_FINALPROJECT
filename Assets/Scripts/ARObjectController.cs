
using UnityEngine;

public class ARObjectController : MonoBehaviour
{
    [Header("Target AR")]
    public Transform targetObject;
    public string targetTag = "ARObject";

    [Header("Rotation")]
    public float rotateStep = 15f;
    public bool rotateChild = true;

    [Header("Scale")]
    public float scaleFactor = 1.15f;
    public float minScale = 0.2f;
    public float maxScale = 3.0f;

    [Header("Optional Feedback")]
    public AudioSource audioSource;

    private Transform scaleOwner;
    private Vector3 initialScale = Vector3.one;

    void Start()
    {
        FindTargetIfNeeded();
    }

    // Menerima target dari MotherboardTracking
    public void SetTarget(Transform newTarget)
    {
        targetObject = newTarget;

        scaleOwner = null;
        initialScale = Vector3.one;

        Debug.Log("Target Motherboard berhasil dihubungkan!");
    }

    public void FindTargetIfNeeded()
    {
        if (targetObject != null) return;

        GameObject found =
            GameObject.FindGameObjectWithTag(targetTag);

        if (found != null)
            SetTarget(found.transform);
    }

    private bool TargetReady()
    {
        if (targetObject == null)
            FindTargetIfNeeded();

        if (targetObject == null)
        {
            Debug.LogWarning("Target AR belum ditemukan!");
            return false;
        }

        return true;
    }

    // Mengambil model Child, bukan Parent tracking
    private Transform GetModelTarget()
    {
        if (rotateChild && targetObject.childCount > 0)
            return targetObject.GetChild(0);

        return targetObject;
    }

    public void RotateLeft()
    {
        if (!TargetReady()) return;

        GetModelTarget().Rotate(
            0f, -rotateStep, 0f, Space.Self
        );

        PlayFeedback();
    }

    public void RotateRight()
    {
        if (!TargetReady()) return;

        GetModelTarget().Rotate(
            0f, rotateStep, 0f, Space.Self
        );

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
        Transform model = GetModelTarget();

        if (scaleOwner != model)
        {
            scaleOwner = model;
            initialScale = model.localScale;
        }

        float currentRatio =
            model.localScale.x / initialScale.x;

        float desiredRatio = Mathf.Clamp(
            currentRatio * factor,
            minScale,
            maxScale
        );

        model.localScale =
            initialScale * desiredRatio;
    }

    private void PlayFeedback()
    {
        if (audioSource != null)
            audioSource.Play();
    }
}
