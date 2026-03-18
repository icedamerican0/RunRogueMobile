using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance;

    [Header("Starter Gun")]
    public AutoShooter starterGun;

    [Header("Base Weapons")]
    public FireWeapon fireWeapon;
    public IceWeapon iceWeapon;
    public LightningWeapon lightningWeapon;
    public PoisonWeapon poisonWeapon;
    public FistWeapon fistWeapon;
    public SwordWeapon swordWeapon;

    [Header("Evolved Weapons")]
    public SteamExplosionWeapon steamExplosionWeapon;
    public ToxicFrostWeapon toxicFrostWeapon;
    public PlasmaExplosionWeapon plasmaExplosionWeapon;

    private List<string> ownedWeapons = new List<string>();
    private int maxWeapons = 2;

    private bool hasEvolvedWeapon = false;
    private string evolvedWeaponName = "";

    private const int MAX_WEAPON_LEVEL = 7;

    void Awake()
    {
        Instance = this;
    }

    public bool HasWeapon(string weaponName)
    {
        if (hasEvolvedWeapon && evolvedWeaponName == weaponName) return true;
        return ownedWeapons.Contains(weaponName);
    }

    public int GetWeaponCount()
    {
        if (hasEvolvedWeapon) return 2;
        return ownedWeapons.Count;
    }

    public List<string> GetOwnedWeapons()
    {
        if (hasEvolvedWeapon)
        {
            return new List<string> { evolvedWeaponName };
        }

        return new List<string>(ownedWeapons);
    }

    public void SelectWeapon(string weaponName)
    {
        // 진화 무기 업그레이드 처리
        if (weaponName == "SteamExplosion")
        {
            if (steamExplosionWeapon != null && steamExplosionWeapon.level < MAX_WEAPON_LEVEL)
            {
                steamExplosionWeapon.UnlockOrUpgrade();
            }
            return;
        }

        if (weaponName == "ToxicFrost")
        {
            if (toxicFrostWeapon != null && toxicFrostWeapon.level < MAX_WEAPON_LEVEL)
            {
                toxicFrostWeapon.UnlockOrUpgrade();
            }
            return;
        }

        if (weaponName == "PlasmaExplosion")
        {
            if (plasmaExplosionWeapon != null && plasmaExplosionWeapon.level < MAX_WEAPON_LEVEL)
            {
                plasmaExplosionWeapon.UnlockOrUpgrade();
            }
            return;
        }

        // 진화 무기 보유 중이면 새 기본 무기 금지
        if (hasEvolvedWeapon)
        {
            Debug.LogWarning("[WeaponManager] 이미 진화 무기를 보유 중입니다. 기본 무기 선택 불가");
            return;
        }

        bool isNewWeapon = !ownedWeapons.Contains(weaponName);

        if (isNewWeapon)
        {
            if (ownedWeapons.Count >= maxWeapons)
            {
                Debug.LogWarning("[WeaponManager] 이미 최대 무기 수 2개를 보유 중입니다.");
                return;
            }

            ownedWeapons.Add(weaponName);
            Debug.Log("[WeaponManager] 새 무기 획득: " + weaponName);

            if (ownedWeapons.Count == 1 && starterGun != null)
            {
                starterGun.DisableStarterGun();
                Debug.Log("[WeaponManager] 첫 무기 선택 완료 -> 스타터건 비활성화");
            }
        }
        else
        {
            if (GetWeaponLevel(weaponName) >= MAX_WEAPON_LEVEL)
            {
                Debug.Log("[WeaponManager] 이미 최대 레벨 7: " + weaponName);
                return;
            }

            Debug.Log("[WeaponManager] 기존 무기 업그레이드: " + weaponName);
        }

        switch (weaponName)
        {
            case "Fire":
                if (fireWeapon != null && fireWeapon.level < MAX_WEAPON_LEVEL) fireWeapon.UnlockOrUpgrade();
                break;
            case "Ice":
                if (iceWeapon != null && iceWeapon.level < MAX_WEAPON_LEVEL) iceWeapon.UnlockOrUpgrade();
                break;
            case "Lightning":
                if (lightningWeapon != null && lightningWeapon.level < MAX_WEAPON_LEVEL) lightningWeapon.UnlockOrUpgrade();
                break;
            case "Poison":
                if (poisonWeapon != null && poisonWeapon.level < MAX_WEAPON_LEVEL) poisonWeapon.UnlockOrUpgrade();
                break;
            case "Fist":
                if (fistWeapon != null && fistWeapon.level < MAX_WEAPON_LEVEL) fistWeapon.UnlockOrUpgrade();
                break;
            case "Sword":
                if (swordWeapon != null && swordWeapon.level < MAX_WEAPON_LEVEL) swordWeapon.UnlockOrUpgrade();
                break;
            default:
                Debug.LogWarning("[WeaponManager] 알 수 없는 무기: " + weaponName);
                break;
        }

        CheckEvolution();
    }

    public List<string> GetUpgradeChoices()
    {
        List<string> results = new List<string>();

        List<string> allWeapons = new List<string>
        {
            "Fire", "Ice", "Lightning", "Poison", "Fist", "Sword"
        };

        // 진화 무기 보유 후
        if (hasEvolvedWeapon)
        {
            List<string> pool = new List<string>();

            if (evolvedWeaponName == "SteamExplosion" && steamExplosionWeapon != null && steamExplosionWeapon.level < MAX_WEAPON_LEVEL)
            {
                pool.Add("SteamExplosion_Upgrade");
                pool.Add("SteamExplosion_Upgrade");
            }

            if (evolvedWeaponName == "ToxicFrost" && toxicFrostWeapon != null && toxicFrostWeapon.level < MAX_WEAPON_LEVEL)
            {
                pool.Add("ToxicFrost_Upgrade");
                pool.Add("ToxicFrost_Upgrade");
            }

            if (evolvedWeaponName == "PlasmaExplosion" && plasmaExplosionWeapon != null && plasmaExplosionWeapon.level < MAX_WEAPON_LEVEL)
            {
                pool.Add("PlasmaExplosion_Upgrade");
                pool.Add("PlasmaExplosion_Upgrade");
            }

            AddPassiveChoices(pool);
            Shuffle(pool);

            while (results.Count < 3 && pool.Count > 0)
            {
                AddUnique(results, pool[0]);
                pool.RemoveAt(0);
            }

            Debug.Log("[WeaponManager] 진화 후 선택지: " + string.Join(", ", results));
            return results;
        }

        // 아직 무기 2개 미만
        if (ownedWeapons.Count < maxWeapons)
        {
            List<string> remainingWeapons = new List<string>();

            foreach (string weapon in allWeapons)
            {
                if (!ownedWeapons.Contains(weapon))
                {
                    remainingWeapons.Add(weapon);
                }
            }

            Shuffle(remainingWeapons);

            int count = Mathf.Min(3, remainingWeapons.Count);
            for (int i = 0; i < count; i++)
            {
                results.Add(remainingWeapons[i]);
            }

            Debug.Log("[WeaponManager] 초기 선택지: " + string.Join(", ", results));
            return results;
        }

        // 무기 2개 가진 뒤엔 업그레이드 우선
        List<string> weightedPool = new List<string>();

        foreach (string weapon in ownedWeapons)
        {
            int level = GetWeaponLevel(weapon);

            if (level < MAX_WEAPON_LEVEL)
            {
                weightedPool.Add(weapon + "_Upgrade");
                weightedPool.Add(weapon + "_Upgrade");
                weightedPool.Add(weapon + "_Upgrade");
            }
        }

        AddPassiveChoices(weightedPool);
        Shuffle(weightedPool);

        while (results.Count < 3 && weightedPool.Count > 0)
        {
            AddUnique(results, weightedPool[0]);
            weightedPool.RemoveAt(0);
        }

        List<string> fallbackPassives = new List<string>();
        AddPassiveChoices(fallbackPassives);
        Shuffle(fallbackPassives);

        while (results.Count < 3 && fallbackPassives.Count > 0)
        {
            AddUnique(results, fallbackPassives[0]);
            fallbackPassives.RemoveAt(0);
        }

        Debug.Log("[WeaponManager] 최종 선택지: " + string.Join(", ", results));
        return results;
    }

    void AddPassiveChoices(List<string> pool)
    {
        pool.Add("Passive_Attack");
        pool.Add("Passive_AttackSpeed");
        pool.Add("Passive_Range");
        pool.Add("Passive_MaxHP");
        pool.Add("Passive_Regen");
        pool.Add("Passive_XP");
        pool.Add("Passive_Magnet");
        pool.Add("Passive_Crit");
    }

    void AddUnique(List<string> list, string value)
    {
        if (!list.Contains(value))
        {
            list.Add(value);
        }
    }

    void CheckEvolution()
    {
        if (hasEvolvedWeapon) return;
        if (ownedWeapons.Count != 2) return;

        // Fire + Ice -> Steam Explosion
        if (HasBaseCombo("Fire", "Ice"))
        {
            int fireLevel = GetWeaponLevel("Fire");
            int iceLevel = GetWeaponLevel("Ice");

            if (fireLevel >= MAX_WEAPON_LEVEL && iceLevel >= MAX_WEAPON_LEVEL)
            {
                EvolveToSteamExplosion();
                return;
            }
        }

        // Ice + Poison -> Toxic Frost
        if (HasBaseCombo("Ice", "Poison"))
        {
            int iceLevel = GetWeaponLevel("Ice");
            int poisonLevel = GetWeaponLevel("Poison");

            if (iceLevel >= MAX_WEAPON_LEVEL && poisonLevel >= MAX_WEAPON_LEVEL)
            {
                EvolveToToxicFrost();
                return;
            }
        }

        // Fire + Lightning -> Plasma Explosion
        if (HasBaseCombo("Fire", "Lightning"))
        {
            int fireLevel = GetWeaponLevel("Fire");
            int lightningLevel = GetWeaponLevel("Lightning");

            if (fireLevel >= MAX_WEAPON_LEVEL && lightningLevel >= MAX_WEAPON_LEVEL)
            {
                EvolveToPlasmaExplosion();
                return;
            }
        }
    }

    bool HasBaseCombo(string weaponA, string weaponB)
    {
        return ownedWeapons.Contains(weaponA) && ownedWeapons.Contains(weaponB);
    }

    int GetWeaponLevel(string weaponName)
    {
        switch (weaponName)
        {
            case "Fire":
                return fireWeapon != null ? fireWeapon.level : 0;
            case "Ice":
                return iceWeapon != null ? iceWeapon.level : 0;
            case "Lightning":
                return lightningWeapon != null ? lightningWeapon.level : 0;
            case "Poison":
                return poisonWeapon != null ? poisonWeapon.level : 0;
            case "Fist":
                return fistWeapon != null ? fistWeapon.level : 0;
            case "Sword":
                return swordWeapon != null ? swordWeapon.level : 0;
            case "SteamExplosion":
                return steamExplosionWeapon != null ? steamExplosionWeapon.level : 0;
            case "ToxicFrost":
                return toxicFrostWeapon != null ? toxicFrostWeapon.level : 0;
            case "PlasmaExplosion":
                return plasmaExplosionWeapon != null ? plasmaExplosionWeapon.level : 0;
        }

        return 0;
    }

    void EvolveToSteamExplosion()
    {
        hasEvolvedWeapon = true;
        evolvedWeaponName = "SteamExplosion";

        if (fireWeapon != null) fireWeapon.unlocked = false;
        if (iceWeapon != null) iceWeapon.unlocked = false;

        ownedWeapons.Clear();

        if (steamExplosionWeapon != null)
        {
            steamExplosionWeapon.UnlockOrUpgrade();
        }

        Debug.Log("[WeaponManager] Fire + Ice -> Steam Explosion 자동 진화 성공!");
    }

    void EvolveToToxicFrost()
    {
        hasEvolvedWeapon = true;
        evolvedWeaponName = "ToxicFrost";

        if (iceWeapon != null) iceWeapon.unlocked = false;
        if (poisonWeapon != null) poisonWeapon.unlocked = false;

        ownedWeapons.Clear();

        if (toxicFrostWeapon != null)
        {
            toxicFrostWeapon.UnlockOrUpgrade();
        }

        Debug.Log("[WeaponManager] Ice + Poison -> Toxic Frost 자동 진화 성공!");
    }

    void EvolveToPlasmaExplosion()
    {
        hasEvolvedWeapon = true;
        evolvedWeaponName = "PlasmaExplosion";

        if (fireWeapon != null) fireWeapon.unlocked = false;
        if (lightningWeapon != null) lightningWeapon.unlocked = false;

        ownedWeapons.Clear();

        if (plasmaExplosionWeapon != null)
        {
            plasmaExplosionWeapon.UnlockOrUpgrade();
        }

        Debug.Log("[WeaponManager] Fire + Lightning -> Plasma Explosion 자동 진화 성공!");
    }

    void Shuffle(List<string> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);

            string temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}