using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum Role { Timofey, Teacher }
    public Role currentRole = Role.Timofey;

    public TimofeyRig timofey;
    public SaveliyRig saveliy;
    public AudioSource voiceSource;

    [Header("Лимит правильного ответа (2 раза в минуту)")]
    public int maxCorrectPerMinute = 2;
    private readonly List<float> _correctUseTimes = new List<float>();

    [Header("События")]
    public int twosCount = 0;
    public int rulerHitThreshold = 6;

    public bool CanUseCorrectAnswer()
    {
        _correctUseTimes.RemoveAll(t => Time.time - t > 60f);
        return _correctUseTimes.Count < maxCorrectPerMinute;
    }

    public void UseCorrectAnswer()
    {
        if (!CanUseCorrectAnswer()) return;
        _correctUseTimes.Add(Time.time);
        twosCount = Mathf.Max(0, twosCount - 1);
    }

    public void RegisterRulerHitOnSaveliy()
    {
        saveliy.HitWithRuler();
        if (saveliy.rulerHits >= rulerHitThreshold)
        {
            saveliy.HitWithSledgehammer();
            PlayVoice("За что?!");
        }
    }

    public void ResolveGrandmaArgument()
    {
        bool grandmaWins = Random.value > 0.45f;
        if (grandmaWins)
        {
            Debug.Log("[EVENT]: Бабушка выиграла спор, Тимофей идёт домой.");
        }
        else
        {
            Debug.Log("[EVENT]: Учительница выиграла, мама Тимофея с битой.");
            timofey.PopAndReassembleHead();
        }
    }

    private void PlayVoice(string phrase)
    {
        Debug.Log($"[VOICE]: {phrase}");
        if (voiceSource != null && !voiceSource.isPlaying)
            voiceSource.Play();
    }
}
