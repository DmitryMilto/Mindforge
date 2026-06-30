using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class SwitchToggle : MonoBehaviour
{
    [SerializeField] private Animator switchAnimator = null;
    bool active;
    bool initialized = false;

    private void Awake()
    {
        GetComponent<Toggle>().onValueChanged.AddListener(OnToggle);
    }

    public void OnToggle(bool value)
    {
        this.active = value;
		
		
        this.switchAnimator.SetBool("switch-" + (value ? "on" : "off"), true);
		
        this.initialized = true;
    }

    void OnEnable()
    {
        if (this.initialized)
        {
            this.switchAnimator.Play("switch-" + (this.active ? "on" : "off"));
        }
    }
}