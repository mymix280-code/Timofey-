using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimofeyRig : MonoBehaviour
{
    [Header("Части тела")]
    public Transform head;
    public Transform watermelonBelly;
    public List<Transform> folds = new List<Transform>();
    public GameObject glasses;

    private Vector3 _headStartLocalPos;
    private Quaternion _headStartLocalRot;
    private bool _isAnimatingHead;

    private void Awake()
    {
        _headStartLocalPos = head.localPosition;
        _headStartLocalRot = head.localRotation;
        if (glasses != null) glasses.SetActive(true);
    }

    public void SetPanic(float panic01)
    {
        for (int i = 0; i < folds.Count; i++)
        {
            float scaleY = Mathf.Lerp(0.65f, 1.35f, panic01);
            float wobble = Mathf.Sin(Time.time * 18f + i) * 0.04f * panic01;
            folds[i].localScale = new Vector3(1.1f + wobble, scaleY, 0.9f);
        }

        watermelonBelly.localScale = Vector3.Lerp(
            new Vector3(1.45f, 1.25f, 1.35f),
            new Vector3(1.62f, 1.35f, 1.50f),
            panic01 * 0.35f
        );
    }

    public void PopAndReassembleHead()
    {
        if (!_isAnimatingHead)
            StartCoroutine(HeadPopRoutine());
    }

    private IEnumerator HeadPopRoutine()
    {
        _isAnimatingHead = true;
        Vector3 velocity = new Vector3(Random.Range(-2f, 2f), 8.5f, -3.5f);
        float t = 0f;

        while (t < 1.2f)
        {
            t += Time.deltaTime;
            velocity.y -= 22f * Time.deltaTime;
            head.localPosition += velocity * Time.deltaTime;
            head.Rotate(360f * Time.deltaTime, 240f * Time.deltaTime, 120f * Time.deltaTime);
            yield return null;
        }

        float r = 0f;
        Vector3 fromPos = head.localPosition;
        Quaternion fromRot = head.localRotation;
        while (r < 0.45f)
        {
            r += Time.deltaTime;
            float k = r / 0.45f;
            head.localPosition = Vector3.Lerp(fromPos, _headStartLocalPos, k);
            head.localRotation = Quaternion.Slerp(fromRot, _headStartLocalRot, k);
            yield return null;
        }

        head.localPosition = _headStartLocalPos;
        head.localRotation = _headStartLocalRot;
        _isAnimatingHead = false;
    }
}
