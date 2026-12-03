using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Stage2SettingsUI : MonoBehaviour {

    [Header("Menu Controller")]
    [SerializeField] private RehabMenuController rehabMenuController;

    [Header("Stage 1 Runtime")]
    [SerializeField] private Stage2CycleController stage2CycleController;
    [SerializeField] private Transform stage2ObjectsParent;

    [Header("Hand Skeletons")]
    [SerializeField] private OVRSkeleton rightHandSkeleton;
    [SerializeField] private OVRSkeleton leftHandSkeleton;

    [Header("Current Config")]
    [SerializeField] private Stage2Config currentConfig = new Stage2Config();

    [Header("Sliders")]
    [SerializeField] private Slider trialsSlider;
    [SerializeField] private Slider timeLimitSlider;
    [SerializeField] private Slider holdDurationSlider;

    [Header("Value Labels")]
    [SerializeField] private TMP_Text trialsValueText;
    [SerializeField] private TMP_Text timeLimitValueText;
    [SerializeField] private TMP_Text holdDurationValueText;

    [Header("Hand Toggles")]
    [SerializeField] private Toggle handRightToggle;
    [SerializeField] private Toggle handLeftToggle;
    [SerializeField] private Toggle handBothToggle;

    [Header("Distance Toggles")]
    [SerializeField] private Toggle distanceNearToggle;
    [SerializeField] private Toggle distanceMediumToggle;
    [SerializeField] private Toggle distanceFarToggle;
    [SerializeField] private Toggle distanceRandomToggle;

    [Header("Size Toggles")]
    [SerializeField] private Toggle sizeSmallToggle;
    [SerializeField] private Toggle sizeMediumToggle;
    [SerializeField] private Toggle sizeLargeToggle;

    [Header("Other Toggles")]
    [SerializeField] private Toggle endlessModeToggle;
    [SerializeField] private Toggle timeLimitToggle;

    [Header("Touch Mode")]
    [SerializeField] private Toggle touchModeToggle;

    private void Start() {
        SetDefaults();
    }

    #region UI Callbacks

    public void OnHandRightChanged(bool isOn) {
        if (!isOn) return;
        currentConfig.handSelection = HandSelection.Right;
    }

    public void OnHandLeftChanged(bool isOn) {
        if (!isOn) return;
        currentConfig.handSelection = HandSelection.Left;
    }

    public void OnHandBothChanged(bool isOn) {
        if (!isOn) return;
        currentConfig.handSelection = HandSelection.Both;
    }

    public void OnEndlessModeChanged(bool isOn) {
        currentConfig.endlessMode = isOn;
        RefreshValueLabels();
    }

    public void OnTrialsAmountChanged(float value) {
        currentConfig.trialsAmount = Mathf.RoundToInt(value);
        RefreshValueLabels();
    }

    public void OnUseTimeLimitChanged(bool isOn) {
        currentConfig.useTimeLimit = isOn;
    }

    public void OnTimeLimitSecondsChanged(float value) {
        currentConfig.timeLimitSeconds = Mathf.Round(value);
        RefreshValueLabels();
    }

    public void OnDistanceNearChanged(bool isOn) { if (isOn) currentConfig.targetDistance = TargetDistance.Near; }
    public void OnDistanceMediumChanged(bool isOn) { if (isOn) currentConfig.targetDistance = TargetDistance.Medium; }
    public void OnDistanceFarChanged(bool isOn) { if (isOn) currentConfig.targetDistance = TargetDistance.Far; }
    public void OnDistanceRandomChanged(bool isOn) { if (isOn) currentConfig.targetDistance = TargetDistance.Random; }

    public void OnTargetSizeSmallChanged(bool isOn) { if (isOn) currentConfig.targetSize = TargetSize.Small; }
    public void OnTargetSizeMediumChanged(bool isOn) { if (isOn) currentConfig.targetSize = TargetSize.Medium; }
    public void OnTargetSizeLargeChanged(bool isOn) { if (isOn) currentConfig.targetSize = TargetSize.Large; }

    public void OnTouchModeChanged(bool isOn) {
        currentConfig.touchMode = isOn ? TouchMode.Hold : TouchMode.Instant;
    }

    public void OnHoldDurationSecondsChanged(float value) {
        currentConfig.holdDurationSeconds = value;
        RefreshValueLabels();
    }

    #endregion

    #region UI Refresh

    private void RefreshValueLabels() {
        if (trialsValueText != null)
            trialsValueText.text = currentConfig.endlessMode ? "∞" : currentConfig.trialsAmount.ToString();

        if (timeLimitValueText != null)
            timeLimitValueText.text = Mathf.RoundToInt(currentConfig.timeLimitSeconds).ToString();

        if (holdDurationValueText != null)
            holdDurationValueText.text = currentConfig.holdDurationSeconds.ToString("F1");
    }

    #endregion

    #region Start Stage

    public void StartStage2() {
        currentConfig.ClampValues();

        OVRSkeleton selectedSkeleton = GetSelectedHandSkeleton();

        if (stage2CycleController != null) {
            stage2CycleController.BeginStage(currentConfig, stage2ObjectsParent, selectedSkeleton);
        }
        else {
            FileLogger.Log("Stage2CycleController NOT assigned!");
        }

        if (rehabMenuController != null) {
            rehabMenuController.StartStage2();
        }
    }

    private OVRSkeleton GetSelectedHandSkeleton() {
        switch (currentConfig.handSelection) {
            case HandSelection.Right:
                return rightHandSkeleton;

            case HandSelection.Left:
                return leftHandSkeleton;

            case HandSelection.Both:
                FileLogger.Log("Both hands selected (not supported yet), defaulting to Right.");
                return rightHandSkeleton;

            default:
                return rightHandSkeleton;
        }
    }

    #endregion

    #region Defaults

    public void SetDefaults() {
        currentConfig.handSelection = HandSelection.Right;
        currentConfig.endlessMode = false;
        currentConfig.trialsAmount = 10;

        currentConfig.useTimeLimit = false;
        currentConfig.timeLimitSeconds = 3;

        currentConfig.targetDistance = TargetDistance.Near;
        currentConfig.targetSize = TargetSize.Small;

        currentConfig.touchMode = TouchMode.Instant;
        currentConfig.holdDurationSeconds = 1f;

        if (handRightToggle != null)
            handRightToggle.isOn = true;

        if (handLeftToggle != null)
            handLeftToggle.isOn = false;

        if (handBothToggle != null)
            handBothToggle.isOn = false;

        SyncControlsWithConfig();
        RefreshValueLabels();
    }

    #endregion

    // Explicit bindings keep the presentation compatible with IL2CPP; no reflection is used.
    public RehabMenuSkin.Settings PresentationSettings() {
        return new RehabMenuSkin.Settings {
            stage = 2,
            hands = new[] { handRightToggle, handLeftToggle, handBothToggle },
            distances = new[] { distanceNearToggle, distanceMediumToggle, distanceFarToggle, distanceRandomToggle },
            sizes = new[] { sizeSmallToggle, sizeMediumToggle, sizeLargeToggle },
            endless = endlessModeToggle, timed = timeLimitToggle,
            trials = trialsSlider, seconds = timeLimitSlider,
            start = StartStage2, reset = SetDefaults,
            hold = touchModeToggle, holdSeconds = holdDurationSlider,
        };
    }

    private void SyncControlsWithConfig() {
        if (handRightToggle != null) handRightToggle.SetIsOnWithoutNotify(currentConfig.handSelection == HandSelection.Right);
        if (handLeftToggle != null) handLeftToggle.SetIsOnWithoutNotify(currentConfig.handSelection == HandSelection.Left);
        if (handBothToggle != null) handBothToggle.SetIsOnWithoutNotify(currentConfig.handSelection == HandSelection.Both);
        if (distanceNearToggle != null) distanceNearToggle.SetIsOnWithoutNotify(currentConfig.targetDistance == TargetDistance.Near);
        if (distanceMediumToggle != null) distanceMediumToggle.SetIsOnWithoutNotify(currentConfig.targetDistance == TargetDistance.Medium);
        if (distanceFarToggle != null) distanceFarToggle.SetIsOnWithoutNotify(currentConfig.targetDistance == TargetDistance.Far);
        if (distanceRandomToggle != null) distanceRandomToggle.SetIsOnWithoutNotify(currentConfig.targetDistance == TargetDistance.Random);
        if (sizeSmallToggle != null) sizeSmallToggle.SetIsOnWithoutNotify(currentConfig.targetSize == TargetSize.Small);
        if (sizeMediumToggle != null) sizeMediumToggle.SetIsOnWithoutNotify(currentConfig.targetSize == TargetSize.Medium);
        if (sizeLargeToggle != null) sizeLargeToggle.SetIsOnWithoutNotify(currentConfig.targetSize == TargetSize.Large);
        if (endlessModeToggle != null) endlessModeToggle.SetIsOnWithoutNotify(currentConfig.endlessMode);
        if (timeLimitToggle != null) timeLimitToggle.SetIsOnWithoutNotify(currentConfig.useTimeLimit);
        if (trialsSlider != null) trialsSlider.SetValueWithoutNotify(currentConfig.trialsAmount);
        if (timeLimitSlider != null) timeLimitSlider.SetValueWithoutNotify(currentConfig.timeLimitSeconds);
        if (holdDurationSlider != null) holdDurationSlider.SetValueWithoutNotify(currentConfig.holdDurationSeconds);
        if (touchModeToggle != null) touchModeToggle.SetIsOnWithoutNotify(currentConfig.touchMode == TouchMode.Hold);
    }
}