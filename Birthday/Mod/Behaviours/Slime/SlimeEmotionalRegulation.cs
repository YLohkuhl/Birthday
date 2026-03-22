using System.Collections;
// ReSharper disable MemberCanBePrivate.Global

namespace Birthday.Mod.Behaviours.Slime;

public class SlimeEmotionalRegulation : SRBehaviour
{
    public const float PREVENT_REGULATION_DURATION = 15; // Seconds!
    public const int MAX_REGULATION_THRESHOLD = 12;
    
    private SlimeEmotions _emotions;
    private float _regulationCount;
    private bool _preventRegulation;
    
    public void Awake() => _emotions = GetComponent<SlimeEmotions>();
    
    public void Update() => RegulateEmotions();

    public void RegulateEmotions()
    {
        if (_preventRegulation) return;
        
        if (_regulationCount >= MAX_REGULATION_THRESHOLD)
        {
            _emotions.Adjust(SlimeEmotions.Emotion.HUNGER, 0.6f);
            _emotions.Adjust(SlimeEmotions.Emotion.AGITATION, 0.6f);
            
            _regulationCount = 0;
            StartCoroutine(PreventRegulation());
            return;
        }
        
        float hunger = _emotions.GetCurr(SlimeEmotions.Emotion.HUNGER);
        float agitation = _emotions.GetCurr(SlimeEmotions.Emotion.AGITATION);

        bool regulated = false;
        
        if (hunger > 0.3f)
        {
            _emotions.Adjust(SlimeEmotions.Emotion.HUNGER, -0.3f);
            regulated = true;
        }

        if (agitation > 0.3f)
        {
            _emotions.Adjust(SlimeEmotions.Emotion.AGITATION, -0.3f);
            regulated = true;
        }
        
        if (regulated)
            _regulationCount++;
    }
    
    private IEnumerator PreventRegulation()
    {
        _preventRegulation = true;
        yield return new WaitForSeconds(PREVENT_REGULATION_DURATION);
        _preventRegulation = false;
    }
}