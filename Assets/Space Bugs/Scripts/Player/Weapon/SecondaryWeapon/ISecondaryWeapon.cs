namespace SpaceBugs
{
    public interface ISecondaryWeapon
    {
        void Fire();

        void Setup(SecondaryWeaponData data);
    }
}