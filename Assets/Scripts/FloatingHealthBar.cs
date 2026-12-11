using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class FloatingHealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void UpdateHealthBar(float currentValue, float maxValue)
    {
        if(slider == null) return;
        
        slider.value = currentValue / maxValue;
    }

    void Update()
    {
        
    }
}
