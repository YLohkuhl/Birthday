using System.Collections.Generic;
using System.Linq;
using Birthday.Mod.Slimes;
using MonomiPark.SlimeRancher.DataModel;
using MonomiPark.SlimeRancher.Regions;
using SRML.SR.SaveSystem;
using SRML.SR.SaveSystem.Data;
using Random = UnityEngine.Random;

// ReSharper disable MemberCanBePrivate.Global

namespace Birthday.Mod.Behaviours.Slime;

public class SlimeBirthdayLink : SRBehaviour, ExtendedData.Participant
{
    public class LinkRadialTrigger : MonoBehaviour
    {
        public List<Identifiable> Identifiables { get; } = [];

        private RegionMember _regionMember;

        public void Awake() => _regionMember = GetComponentInParent<RegionMember>();

        public void OnTriggerEnter(Collider other)
        {
            if (!CellDirector.IsOnRanch(_regionMember)) return;

            var identifiable = other.gameObject.GetComponent<Identifiable>();
            
            if (!identifiable || !Identifiable.IsSlime(identifiable.id) ||
                identifiable.id == Birthday.Id.BIRTHDAY_SLIME)
                return;

            if (GlobalBirthdayDatabase.GetLinked(identifiable.GetActorId())) return;

            Identifiables.AddIfDoesNotContain(identifiable);
        }

        public void OnTriggerExit(Collider other)
        {
            if (!CellDirector.IsOnRanch(_regionMember)) return;

            var identifiable = other.gameObject.GetComponent<Identifiable>();
            if (!identifiable || !Identifiable.IsSlime(identifiable.id)) return;

            Identifiables.Remove(identifiable);
        }
    }

    public class LinkedSlime(
        long actorId,
        SlimeEmotions emotions)
    {
        public long ActorId { get; } = actorId;
        
        public SlimeEmotions Emotions { get; } = emotions;

        public Transform Transform { get; } = emotions.transform;
    }

    public const float LINK_DURATION = 24;
    public const float LINK_MAXIMUM_DISTANCE = 20;
    
    public const float COMPENSATION_INTERVAL = 12;
    public const float ABILITY_COOLDOWN = 8;

    public const int MIN_COMPENSATION_AMOUNT = 150;
    public const int MAX_COMPENSATION_AMOUNT = 200;

    public TimeDirector timeDir;

    public LinkedSlime linkedSlime;

    private LineRenderer _visibleLink;
    private LinkRadialTrigger _radialTrigger;

    private long _linkedActorId;

    private double _linkDuration;
    private double _nextCompensation;
    private double _abilityCooldown;

    public void Awake()
    {
        timeDir = SceneContext.Instance.TimeDirector;
        
        _visibleLink = GetComponentInChildren<LineRenderer>();
        _radialTrigger = GetComponentInChildren<LinkRadialTrigger>();

        _abilityCooldown = timeDir.HoursFromNowOrStart(ABILITY_COOLDOWN);
    }

    public void Start()
    {
        if (!linkedSlime.IsNull() || _linkedActorId == 0) return;

        var actor = FindActorFromId(_linkedActorId);
        if (actor.IsNull())
        {
            DestroyLink(true);
            return;
        }
        
        linkedSlime = new LinkedSlime(actor.actorId, actor.transform.GetComponent<SlimeEmotions>());
        GlobalBirthdayDatabase.SetLinked(linkedSlime.ActorId, true);
    }

    public void Update()
    {
        if (!linkedSlime?.Transform && _linkedActorId != 0)
        {
            DestroyLink(true);
            return;
        }
        
        if (timeDir.HasReached(_linkDuration) && _linkDuration != 0)
        {
            _abilityCooldown = timeDir.HoursFromNowOrStart(ABILITY_COOLDOWN);
            DestroyLink();
            return;
        }

        if (linkedSlime.IsNull() && timeDir.HasReached(_abilityCooldown) && _abilityCooldown != 0)
        {
            Identifiable selected = Select();
            if (!selected)
                _abilityCooldown = timeDir.HoursFromNowOrStart(ABILITY_COOLDOWN);
            else
                CreateLink(selected);
            return;
        }

        DestroyLinkIfTooFar();
        VisualizeLink();
        
        RegulateLinkedEmotions();
        Compensate();
    }

    public void ReadData(CompoundDataPiece piece)
    {
        _linkedActorId = piece.GetValue<long>("linkedActorId");
        _linkDuration = piece.GetValue<double>("linkDuration");
        _nextCompensation = piece.GetValue<double>("nextCompensation");
        _abilityCooldown = piece.GetValue<double>("abilityCooldown");
    }

    public void WriteData(CompoundDataPiece piece)
    {
        piece.SetPiece("linkedActorId", _linkedActorId);
        piece.SetPiece("linkDuration", _linkDuration);
        piece.SetPiece("nextCompensation", _nextCompensation);
        piece.SetPiece("abilityCooldown", _abilityCooldown);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void CreateLink(Identifiable ident)
    {
        linkedSlime = new LinkedSlime(ident.GetActorId(), ident.GetComponent<SlimeEmotions>());
        GlobalBirthdayDatabase.SetLinked(linkedSlime.ActorId, true);
        
        _linkedActorId = linkedSlime.ActorId;
        _linkDuration = timeDir.HoursFromNowOrStart(LINK_DURATION);
        _nextCompensation = timeDir.HoursFromNowOrStart(COMPENSATION_INTERVAL);
    }

    public void DestroyLink(bool linkedIsNull = false)
    {
        GlobalBirthdayDatabase.SetLinked(linkedIsNull ? _linkedActorId : linkedSlime.ActorId, false);
        linkedSlime = null;
            
        _linkedActorId = 0;
        _linkDuration = 0;
        _nextCompensation = 0;
        _abilityCooldown = timeDir.HoursFromNowOrStart(ABILITY_COOLDOWN);
    }

    public void Compensate()
    {
        if (!timeDir.HasReached(_nextCompensation) || _nextCompensation == 0) return;

        SceneContext.Instance.PlayerState.AddCurrency(
            Random.Range(MIN_COMPENSATION_AMOUNT, MAX_COMPENSATION_AMOUNT), Birthday.CoinsType.BIRTHDAY);
        _nextCompensation = timeDir.HoursFromNowOrStart(COMPENSATION_INTERVAL);
    }

    public void RegulateLinkedEmotions()
    {
        if (linkedSlime.IsNull()) return;

        var emotions = linkedSlime.Emotions;

        float hunger = emotions.GetCurr(SlimeEmotions.Emotion.HUNGER);
        float agitation = emotions.GetCurr(SlimeEmotions.Emotion.AGITATION);

        if (hunger > 0.3f)
            emotions.Adjust(SlimeEmotions.Emotion.HUNGER, -0.2f);

        if (agitation > 0.3f)
            emotions.Adjust(SlimeEmotions.Emotion.AGITATION, -0.2f);
    }

    public void DestroyLinkIfTooFar()
    {
        if (linkedSlime.IsNull()) return;
        
        Vector3 pos = transform.position;
        Vector3 linkedPos = linkedSlime.Transform.position;

        float distance = Vector3.Distance(pos, linkedPos);

        if (distance > LINK_MAXIMUM_DISTANCE)
            DestroyLink();
    }

    public void VisualizeLink()
    {
        if (linkedSlime.IsNull())
        {
            if (_visibleLink.positionCount > 0)
                _visibleLink.positionCount = 0;
            return;
        }

        Vector3 pos = transform.position;
        Vector3 linkedPos = linkedSlime.Transform.position;

        float distance = Vector3.Distance(pos, linkedPos);

        int linkColor = distance > 15f ? 2 :
            distance > 5f ? 1 : 
            0;

        float linkWidth = distance > 15f ? 0.1f :
            distance > 5f ? 0.2f :
            0.3f;

        SetColor(linkColor);

        _visibleLink.startWidth = linkWidth;
        _visibleLink.endWidth = linkWidth;

        _visibleLink.positionCount = 2;
        _visibleLink.SetPositions([transform.position, linkedSlime.Transform.position]);
        return;

        void SetColor(int index)
        {
            var gradient = new Gradient();
            gradient.SetKeys(BirthdaySlime.VisualLinkColors[index], BirthdaySlime.VisualLinkAlphas);
            _visibleLink.colorGradient = gradient;
        }
    }

    private static ActorModel FindActorFromId(long actorId)
    {
        var gameModel = SceneContext.Instance.GameModel;
        if (gameModel.actors.Get(actorId).IsNull()) return null;
        
        ActorModel model = gameModel.actors[actorId];
        return !Identifiable.IsSlime(model.ident) ? null : model;
    }

    private Identifiable Select()
    {
        var where = _radialTrigger.Identifiables
            .Where(x =>
            {
                if (x is null) return false;

                var data = GlobalBirthdayDatabase.GetData(x.GetActorId());
                return data.IsNotNull() && !data.Linked;
            }).ToList();

        if (where.Count < 1)
            return null;

        int rand = Random.Range(0, where.Count);
        return where[rand];
    }
}