using System;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "State_FloorProgress", menuName = "Game Data/Floor Progress State")]
public class FloorProgressState : ScriptableObject, INotifyBindablePropertyChanged
{
    [SerializeField, DontCreateProperty] private int currentFloor = 1;

    public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;

    [CreateProperty]
    public int CurrentFloor
    {
        get => currentFloor;
        private set
        {
            int safeFloor = Mathf.Max(1, value);
            if (currentFloor == safeFloor)
            {
                return;
            }

            currentFloor = safeFloor;
            NotifyFloorChanged();
        }
    }

    [CreateProperty]
    public string FloorDisplayText => $"Floor {CurrentFloor}";

    public void ResetToFirstFloor()
    {
        currentFloor = 1;
        NotifyFloorChanged();
    }

    public void AdvanceToNextFloor()
    {
        CurrentFloor += 1;
    }

    private void NotifyFloorChanged()
    {
        propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(nameof(CurrentFloor)));
        propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(nameof(FloorDisplayText)));
    }
}