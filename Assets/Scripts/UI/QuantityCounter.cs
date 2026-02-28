using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class QuantityCounter : MonoBehaviour
{
    [SerializeField] private SpawnerValuesKeeper _values;

    private TextMeshProUGUI _text;

    private int _createdCount;
    private int _spawnedCount;
    private int _activeCount;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        _values.CreatedCountChanged += OnCreatedChanged;
        _values.SpawnedCountChanged += OnSpawnedChanged;
        _values.ActiveCountChanged += OnActiveChanged;
    }

    private void OnDisable()
    {
        _values.CreatedCountChanged -= OnCreatedChanged;
        _values.SpawnedCountChanged -= OnSpawnedChanged;
        _values.ActiveCountChanged -= OnActiveChanged;
    }

    private void OnCreatedChanged(int value)
    {
        _createdCount = value;
        UpdateText();
    }

    private void OnSpawnedChanged(int value)
    {
        _spawnedCount = value;
        UpdateText();
    }

    private void OnActiveChanged(int value)
    {
        _activeCount = value;
        UpdateText();
    }

    private void UpdateText()
    {
        _text.text =
            $"Создано пулом: {_createdCount}\n" +
            $"Всего заспавнено: {_spawnedCount}\n" +
            $"На сцене: {_activeCount}";
    }
}
