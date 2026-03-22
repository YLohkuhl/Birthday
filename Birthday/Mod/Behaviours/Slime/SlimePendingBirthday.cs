using System.Collections.Generic;

namespace Birthday.Mod.Behaviours.Slime;

public class SlimePendingBirthday : SRBehaviour // temp behaviour for inactive slimes chosen for a birthday
{
    private GlobalBirthdaySpawner _spawner;
    private GlobalBirthdayDatabase.BirthdayData _data;

    private List<GameObject> _inactiveParty;
    
    public void Start()
    {
        _spawner = GlobalBirthdayHandler.GetComponent<GlobalBirthdaySpawner>();
        
        if (_inactiveParty.Count > 0) return;
        _inactiveParty = _spawner.SpawnParty(gameObject);
    }
    
    private void Update()
    {
        if (!gameObject.activeSelf) return;
        
        _data.Pending = false;
        _data.Cooldown = GlobalBirthdayDatabase.CreateCooldown();
        
        _inactiveParty.ForEach(x => x?.SetActive(true));
        _spawner.CreateBirthdayActions().ForEach(x => x.Invoke(gameObject));
        
        BirthdayConsole.LogWarning($"Birthday is no longer pending! ({gameObject.name})");
        Destroy(this);
    }

    public void Setup(GlobalBirthdayDatabase.BirthdayData data, List<GameObject> inactiveParty = null)
    {
        _data = data;
        _inactiveParty = inactiveParty ?? [];
    }
}