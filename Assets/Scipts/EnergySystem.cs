using UnityEngine;

public class EnergySystem : MonoBehaviour
{
    [Header("Начальное состояние")]
    [Range(0f, 100f)] [SerializeField] private float initialEnergy = 50f;
    [SerializeField] private bool lighthouseStartsOn = true;

    [Header("Баланс энергии (в секунду)")]
    [Min(0f)] [SerializeField] private float lighthouseDrainPerSecond = 0.2f;
    [Min(0f)] [SerializeField] private float generatorProductionPerSecond = 2f;

    [Header("Связи")]
    [SerializeField] private EndingManager endingManager;

    private float currentEnergy;
    private bool generatorActive;
    private bool lighthouseIsOn;
    private bool ended;

    public float CurrentEnergy => currentEnergy;
    public bool GeneratorActive => generatorActive;
    public bool LighthouseIsOn => lighthouseIsOn;

    private void Awake()
    {
        currentEnergy = Mathf.Clamp(initialEnergy, 0f, 100f);
        lighthouseIsOn = lighthouseStartsOn;
    }

    private void Update()
    {
        if (ended) return;

        float change = 0f;

        if (lighthouseIsOn)
            change -= lighthouseDrainPerSecond * Time.deltaTime;

        if (generatorActive)
            change += generatorProductionPerSecond * Time.deltaTime;

        currentEnergy = Mathf.Clamp(currentEnergy + change, 0f, 100f);

        if (currentEnergy >= 100f)
        {
            ended = true;
            if (endingManager != null) endingManager.ShowGoodEnding();
        }
        else if (currentEnergy <= 0f)
        {
            ended = true;
            if (endingManager != null) endingManager.ShowBadEnding();
        }
    }

    public void SetGeneratorActive(bool active)
    {
        generatorActive = active;
    }

    public void ToggleLighthouse()
    {
        if (ended) return;
        lighthouseIsOn = !lighthouseIsOn;
    }

    public void AddEnergy(float amount)
    {
        if (ended || amount <= 0f) return;
        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0f, 100f);
    }
}
