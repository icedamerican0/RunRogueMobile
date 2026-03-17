using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public AutoShooter starterGun;

    public FireWeapon fireWeapon;
    public IceWeapon iceWeapon;
    public LightningWeapon lightningWeapon;
    public PoisonWeapon poisonWeapon;
    public FistWeapon fistWeapon;
    public SwordWeapon swordWeapon;

    private bool firstWeaponChoiceDone = false;

    public List<WeaponChoiceData> GetUpgradeChoices()
    {
        List<WeaponChoiceData> allChoices = new List<WeaponChoiceData>();

        // FIRST LEVEL UP → choose weapon only
        if (!firstWeaponChoiceDone)
        {
            if (starterGun != null)
                starterGun.DisableStarterGun();

            allChoices.Add(new WeaponChoiceData("Fire", () => SelectFire()));
            allChoices.Add(new WeaponChoiceData("Ice", () => SelectIce()));
            allChoices.Add(new WeaponChoiceData("Lightning", () => SelectLightning()));
            allChoices.Add(new WeaponChoiceData("Poison", () => SelectPoison()));
            allChoices.Add(new WeaponChoiceData("Fist", () => SelectFist()));
            allChoices.Add(new WeaponChoiceData("Sword", () => SelectSword()));

            Shuffle(allChoices);
            return allChoices.GetRange(0, 3);
        }

        // AFTER FIRST WEAPON → unlock or upgrade
        if (fireWeapon != null)
            allChoices.Add(new WeaponChoiceData(
                fireWeapon.unlocked ? "Upgrade Fire" : "Unlock Fire",
                () => SelectFire()
            ));

        if (iceWeapon != null)
            allChoices.Add(new WeaponChoiceData(
                iceWeapon.unlocked ? "Upgrade Ice" : "Unlock Ice",
                () => SelectIce()
            ));

        if (lightningWeapon != null)
            allChoices.Add(new WeaponChoiceData(
                lightningWeapon.unlocked ? "Upgrade Lightning" : "Unlock Lightning",
                () => SelectLightning()
            ));

        if (poisonWeapon != null)
            allChoices.Add(new WeaponChoiceData(
                poisonWeapon.unlocked ? "Upgrade Poison" : "Unlock Poison",
                () => SelectPoison()
            ));

        if (fistWeapon != null)
            allChoices.Add(new WeaponChoiceData(
                fistWeapon.unlocked ? "Upgrade Fist" : "Unlock Fist",
                () => SelectFist()
            ));

        if (swordWeapon != null)
            allChoices.Add(new WeaponChoiceData(
                swordWeapon.unlocked ? "Upgrade Sword" : "Unlock Sword",
                () => SelectSword()
            ));

        Shuffle(allChoices);

        int count = Mathf.Min(3, allChoices.Count);
        return allChoices.GetRange(0, count);
    }

    void SelectFire()
    {
        if (fireWeapon != null) fireWeapon.UnlockOrUpgrade();
        firstWeaponChoiceDone = true;
    }

    void SelectIce()
    {
        if (iceWeapon != null) iceWeapon.UnlockOrUpgrade();
        firstWeaponChoiceDone = true;
    }

    void SelectLightning()
    {
        if (lightningWeapon != null) lightningWeapon.UnlockOrUpgrade();
        firstWeaponChoiceDone = true;
    }

    void SelectPoison()
    {
        if (poisonWeapon != null) poisonWeapon.UnlockOrUpgrade();
        firstWeaponChoiceDone = true;
    }

    void SelectFist()
    {
        if (fistWeapon != null) fistWeapon.UnlockOrUpgrade();
        firstWeaponChoiceDone = true;
    }

    void SelectSword()
    {
        if (swordWeapon != null) swordWeapon.UnlockOrUpgrade();
        firstWeaponChoiceDone = true;
    }

    void Shuffle(List<WeaponChoiceData> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            WeaponChoiceData temp = list[i];
            list[i] = list[rand];
            list[rand] = temp;
        }
    }
}

[System.Serializable]
public class WeaponChoiceData
{
    public string label;
    public System.Action action;

    public WeaponChoiceData(string label, System.Action action)
    {
        this.label = label;
        this.action = action;
    }
}