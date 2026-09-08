using UnityEngine;
using UnityEngine.UI;

public class CrosshairView : MonoBehaviour
{
    public static CrosshairView Instance { get; private set; }

    [SerializeField] private Image crosshairImage;
    [SerializeField] private Sprite[] availableCrosshairs;

    private const string PREF_CROSSHAIR_INDEX = "crosshair_index";

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        int savedIndex = PlayerPrefs.GetInt(PREF_CROSSHAIR_INDEX, 0);
        ApplyCrosshair(savedIndex);
    }

    public void ApplyCrosshair(int index)
    {
        if (crosshairImage == null || availableCrosshairs == null) return;
        if (index < 0 || index >= availableCrosshairs.Length) return;

        crosshairImage.sprite = availableCrosshairs[index];
    }

    public Sprite[] AvailableCrosshairs => availableCrosshairs;
}