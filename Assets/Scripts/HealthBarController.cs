using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    // Start is called before the first frame update
    public Slider healthBar;
    public Gradient healthIndicator;
    public Image fill;

    public void setMaxHealth(int Health)
    {
        healthBar.maxValue = Health;
        healthBar.value = Health;
        fill.color = healthIndicator.Evaluate(1);
    }

    public void SetHealthBar(int health)
    {
        healthBar.value = health;
        fill.color = healthIndicator.Evaluate(healthBar.normalizedValue);

     
    }
}
