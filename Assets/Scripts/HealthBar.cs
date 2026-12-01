using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image fillImage;

    [Header("Color Settings")]
    [SerializeField] private Gradient healthGradient;


    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        float fillAmount = Mathf.Clamp01(currentHealth / maxHealth);

        fillImage.fillAmount = fillAmount;
        fillImage.color = healthGradient.Evaluate(fillAmount);
    }
}