public interface IDissabledTab
{
    bool IsActive { get; }

    void OnDisabledClicked();
    void SetLockTabButton(bool locked);
}