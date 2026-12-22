using TMPro;
using UnityEngine;

// Boss name and health bar, shown during the fight. Fill works like PlayerBars.
public class BossHealthBar : MonoBehaviour
{
    public CombatStats boss;
    public string bossName = "The Hollow Warden";
    public GameObject root;
    public TMP_Text nameLabel;
    public RectTransform healthFill;

    public bool Visible => root.activeSelf;

    void Awake()
    {
        nameLabel.text = bossName;
        root.SetActive(false);
    }

    public void Show() => root.SetActive(true);
    public void Hide() => root.SetActive(false);

    void Update()
    {
        if (!root.activeSelf) return;
        Vector2 max = healthFill.anchorMax;
        max.x = Mathf.Clamp01((float)boss.Health / boss.MaxHealth);
        healthFill.anchorMax = max;
    }
}
