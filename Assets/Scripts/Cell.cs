using UnityEngine;
public class Cell : MonoBehaviour
{
    public int Row { get; private set; }
    public int Column { get; private set; }
    public bool isAvailable { get; private set; } = true;

    public void Setup(int row, int col)
    {
        Row = row;
        Column = col;
        gameObject.name = $"Cell_{row}_{col}";
    }

    public bool PlaceObject(GameObject plantPrefab)
    {
        if (!isAvailable) return false;

        // Отримуємо компонент рослини, щоб дізнатися її ціну
        Plant plantScript = plantPrefab.GetComponent<Plant>();
        
        // Перевіряємо баланс через GameManager
        if (GameManager.Instance.CanAfford(plantScript.plantCost))
        {
            // Якщо достатньо Sun, віднімаємо Cost і ставимо рослину
            GameManager.Instance.SpendSun(plantScript.plantCost);
            Instantiate(plantPrefab, transform.position, Quaternion.identity, transform);
            isAvailable = false;
            return true;
        }
        else
        {
            Debug.Log("Недостатньо Sun для посадки!");
            return false;
        }
    }
}