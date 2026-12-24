using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public Slider healthSlider;

    public void TakeDamage(float amount)
    {
        healthSlider.value -= amount;
        if (healthSlider.value <= 0)
        {
            Destroy(gameObject);
        }
    }
}
