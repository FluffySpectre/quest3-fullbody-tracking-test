using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class PassthroughToggle : MonoBehaviour
{
    public UnityEvent passthroughEnabled;
    public UnityEvent passthroughDisabled;

    [SerializeField] private TMP_Text _worldText;

    // Drag your OVRPassthroughLayer component here in the Inspector
    [SerializeField] private OVRPassthroughLayer _passthroughLayer;

    private bool _passthroughEnabled;

    private const string _passthroughOffText = "VR";
    private const string _passthroughOnText = "Passthrough";

    private void Awake()
    {
        if (_passthroughLayer == null)
            _passthroughLayer = FindFirstObjectByType<OVRPassthroughLayer>();
    }

    private void Start()
    {
        EnforcePassthroughState();
    }

    /// <summary>
    /// Swaps the passthrough state on/off.
    /// </summary>
    public void SwapPassthroughState()
    {
        _passthroughEnabled = !_passthroughEnabled;
        EnforcePassthroughState();
    }

    private void EnforcePassthroughState()
    {
        if (_passthroughLayer != null)
            _passthroughLayer.hidden = !_passthroughEnabled;

            if (_passthroughEnabled) passthroughEnabled.Invoke();
            else passthroughDisabled.Invoke();

        _worldText.text = _passthroughEnabled ? _passthroughOnText : _passthroughOffText;
    }
}
